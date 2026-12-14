import os
import sys

# Папка, из которой запустили программу (нужна для относительных путей в аргументах)
ORIG_CWD = os.getcwd()

# Внутри exe obspy строит пути к своим файлам относительно текущей папки,
# поэтому в exe переходим в папку с распакованными файлами программы.
if getattr(sys, "frozen", False):
    os.chdir(sys._MEIPASS)

from obspy import UTCDateTime, read
from obspy.clients.fdsn import Client
from obspy.geodetics import locations2degrees, gps2dist_azimuth
from obspy.clients.fdsn.header import FDSNNoDataException
from obspy.taup import TauPyModel
import os
import json
import msgpack
import numpy as np
import zlib
from pathlib import Path
from typing import List, Dict, Any, Optional
import base64
import argparse, sys
import tempfile
import zipfile
import csv
from datetime import datetime as _dt


# ============================================================================
# КОНСТАНТЫ И НАСТРОЙКИ
# ============================================================================

class SACConfig:
    """Конфигурация для обработки SAC файлов"""
    DEFAULT_CLIENT = "IRIS"   # FDSN клиент по умолчанию (IRIS = EarthScope)
    DEFAULT_OUTPUT_DIR = "SAC_PROCESSED"
    DEFAULT_CHANNELS = "BH?"  # Широкополосные сейсмические каналы
    DEFAULT_NETWORK = "*"     # все сети выбранного центра
    # Таймаут запросов к FDSN-серверу, секунд (по умолчанию в obspy 120 — мало для больших выборок)
    CLIENT_TIMEOUT = 300

    # Каталоги, где ищем параметры события (по порядку, пока один не ответит)
    EVENT_CLIENTS = ["USGS", "IRIS"]

    # Запас записи ДО события, секунд (нужен для оценки уровня шума)
    PRE_EVENT_SECONDS = 600
    # Поиск события вокруг введённого времени, минут в обе стороны
    EVENT_SEARCH_MINUTES = 10
    # Минимальная магнитуда при поиске в каталоге
    EVENT_MIN_MAGNITUDE = 6.0

    # Модель Земли для теоретических времён пробега
    TAUP_MODEL = "iasp91"
    # Групповые скорости для границ окна поверхностных волн, км/с (приблизительно)
    SURFACE_VELOCITY_FAST = 4.5
    SURFACE_VELOCITY_SLOW = 3.0
    KM_PER_DEGREE = 111.195

    # Значения по умолчанию для отсутствующих координат
    UNDEFINED_VALUE = -12345.0


# Центры данных сменили имена: пробуем новое, а если версия obspy его не знает, берём старое
CLIENT_ALIASES = {
    "IRIS": "EARTHSCOPE",   # IRIS теперь EarthScope
    "RESIF": "EPOSFR",      # RESIF теперь EPOS-FR (старые веб-сервисы закрываются в 2026)
}


def _make_client(name: str):
    """FDSN-клиент по имени центра с учётом переименований."""
    key = (name or "").strip().upper()

    new_name = CLIENT_ALIASES.get(key)
    if new_name:
        try:
            return Client(new_name, timeout=SACConfig.CLIENT_TIMEOUT)
        except Exception:
            pass

    return Client(name, timeout=SACConfig.CLIENT_TIMEOUT)


# ============================================================================
# КЛАСС ДЛЯ ЗАГРУЗКИ И ОБРАБОТКИ ДАННЫХ
# ============================================================================

class SACDataProcessor:
    """Основной класс для работы с сейсмическими данными и SAC файлами"""

    def __init__(self, client_name: str = None, output_dir: str = None):
        """
        Инициализация процессора

        Args:
            client_name: имя FDSN клиента (RESIF, IRIS, etc.)
            output_dir: папка для сохранения результатов
        """
        self.client_name = client_name or SACConfig.DEFAULT_CLIENT
        self._client = None
        self.output_dir = Path(output_dir or SACConfig.DEFAULT_OUTPUT_DIR)
        self.output_dir.mkdir(exist_ok=True)

    @property
    def client(self):
        """FDSN-клиент создаётся при первом обращении, а не при запуске:
        для разбора локальных файлов интернет не нужен."""
        if self._client is None:
            print(f"    Подключение к центру данных {self.client_name}...")
            self._client = _make_client(self.client_name)
        return self._client

    # ============================================================================
    # ЭТАП 1: ЗАГРУЗКА ДАННЫХ С FDSN СЕРВЕРА
    # ============================================================================

    def download_event_data(self,
                            event_time: str,
                            duration_seconds: int = 3600,
                            pre_seconds: int = SACConfig.PRE_EVENT_SECONDS,
                            search_minutes: int = SACConfig.EVENT_SEARCH_MINUTES,
                            min_magnitude: float = SACConfig.EVENT_MIN_MAGNITUDE,
                            network: str = "*",
                            station: str = "*",
                            location: str = "*",
                            channel: str = None) -> Dict[str, Any]:

        print(f"[1/3] Поиск события в каталоге около {event_time}...")

        event = self.find_event(UTCDateTime(event_time), search_minutes, min_magnitude)
        origin = UTCDateTime(event["origin_time"])

        print(f"    Событие: M{event['magnitude']}, {event['origin_time']}, "
              f"глубина {event['depth_km']} км")

        # Окно записи: pre_seconds до события (шум) и duration_seconds после него
        t0 = origin - pre_seconds
        t1 = origin + duration_seconds

        print(f"    Запрос волновых форм: {t0} ... {t1}")
        print(f"    Центр данных: {self.client_name}, сети: {network}, "
              f"каналы: {channel or SACConfig.DEFAULT_CHANNELS}")

        if network in ("*", "", None) and self.client_name.upper() not in ("RESIF",):
            print("    Внимание: выбраны все сети крупного центра, запрос может быть очень "
                  "большим и долгим. Если станет слишком долго, укажите сети, например IU,II.")

        st = self.client.get_waveforms(
            network=network,
            station=station,
            location=location,
            channel=channel or SACConfig.DEFAULT_CHANNELS,
            starttime=t0,
            endtime=t1
        )

        print(f"    Получено трасс: {len(st)}")

        # Метаданные станций с откликами: нужны и для координат, и для снятия отклика
        # (параметр attach_response в obspy устарел, поэтому запрашиваем отдельно)
        print("    Запрос откликов и координат станций...")
        try:
            inventory = self.client.get_stations(
                network=network,
                station=station,
                location=location,
                channel=channel or SACConfig.DEFAULT_CHANNELS,
                starttime=t0,
                endtime=t1,
                level="response"
            )
        except Exception as e:
            raise RuntimeError(f"Не удалось получить отклики станций: {e}")

        return self._process_stream_to_sac(st, event, inventory)

    # ============================================================================
    # ПОИСК СОБЫТИЯ В КАТАЛОГЕ
    # ============================================================================

    def find_event(self, approx_time: UTCDateTime,
                   search_minutes: int = SACConfig.EVENT_SEARCH_MINUTES,
                   min_magnitude: float = SACConfig.EVENT_MIN_MAGNITUDE) -> Dict[str, Any]:
        """
        Ищет событие в каталоге вокруг заданного времени и возвращает
        параметры самого сильного из найденных (время в очаге, координаты,
        глубину, магнитуду).
        """
        start = approx_time - search_minutes * 60
        end = approx_time + search_minutes * 60

        last_error = None
        for name in SACConfig.EVENT_CLIENTS:
            try:
                catalog = _make_client(name).get_events(
                    starttime=start,
                    endtime=end,
                    minmagnitude=min_magnitude,
                    orderby="magnitude"
                )
            except Exception as e:
                last_error = e
                print(f"    Каталог {name} недоступен: {e}")
                continue

            if len(catalog) == 0:
                last_error = None
                continue

            ev = catalog[0]
            origin = ev.preferred_origin() or ev.origins[0]
            magnitude = ev.preferred_magnitude() or (ev.magnitudes[0] if ev.magnitudes else None)

            return {
                "id": str(ev.resource_id),
                "origin_time": str(origin.time),
                "latitude": origin.latitude,
                "longitude": origin.longitude,
                "depth_km": (origin.depth or 0.0) / 1000.0,
                "magnitude": magnitude.mag if magnitude is not None else None,
                "catalog": name
            }

        if last_error is not None:
            raise RuntimeError(f"Не удалось обратиться к каталогам событий: {last_error}")

        raise ValueError(
            f"В каталогах не найдено событий с магнитудой от {min_magnitude} "
            f"в пределах ±{search_minutes} мин от {approx_time}. "
            f"Проверьте время или увеличьте окно поиска.")

    # ============================================================================
    # ТЕОРЕТИЧЕСКИЕ ВРЕМЕНА ВСТУПЛЕНИЙ
    # ============================================================================

    def _compute_arrivals(self, event: Dict[str, Any], origin: UTCDateTime,
                          record: Dict[str, Any], record_start: UTCDateTime):
        """
        Считает времена вступлений P, S и границы окна поверхностных волн.

        Все значения в секундах ОТ НАЧАЛА ЗАПИСИ (удобно искать отсчёт
        в массиве). None, если фаза для этого расстояния не существует.
        """
        lat = record.get("station_latitude")
        lon = record.get("station_longitude")

        if event.get("latitude") is None or event.get("longitude") is None:
            return None

        if (lat is None or lon is None
                or lat == SACConfig.UNDEFINED_VALUE or lon == SACConfig.UNDEFINED_VALUE):
            return None

        try:
            distance_deg = locations2degrees(
                event["latitude"], event["longitude"], lat, lon)

            if getattr(self, "_taup", None) is None:
                self._taup = TauPyModel(model=SACConfig.TAUP_MODEL)

            def first_arrival(phase_group):
                arrivals = self._taup.get_travel_times(
                    source_depth_in_km=event.get("depth_km") or 0.0,
                    distance_in_degree=distance_deg,
                    phase_list=[phase_group])
                if not arrivals:
                    return None, None
                first = min(arrivals, key=lambda a: a.time)
                return float(first.time), first.name

            t_p, name_p = first_arrival("ttp")
            t_s, name_s = first_arrival("tts")

            origin_offset = float(origin - record_start)  # секунд от начала записи до события
            distance_km = distance_deg * SACConfig.KM_PER_DEGREE

            def offset(t):
                return None if t is None else origin_offset + t

            return {
                "distance_deg": float(distance_deg),
                "p_offset_s": offset(t_p),
                "p_phase": name_p,
                "s_offset_s": offset(t_s),
                "s_phase": name_s,
                "surf_start_offset_s": offset(distance_km / SACConfig.SURFACE_VELOCITY_FAST),
                "surf_end_offset_s": offset(distance_km / SACConfig.SURFACE_VELOCITY_SLOW),
                "origin_offset_s": origin_offset
            }
        except Exception as e:
            print(f"    Не удалось посчитать времена вступлений: {e}")
            return None

    # ============================================================================
    # ЭТАП 2: КОНВЕРТАЦИЯ В SAC ФОРМАТ
    # ============================================================================

    def _process_stream_to_sac(self, stream, event: Dict[str, Any],
                               inventory=None) -> Dict[str, Any]:
        """
        Обрабатывает Stream, сохраняет SAC-файлы
        и формирует единую структуру события.

        Args:
            stream: Obspy Stream объект
            event: параметры события из каталога (find_event)

        Returns:
            Словарь с информацией о событии и его записях
        """

        print("[2/3] Обработка сейсмических данных...")

        records = []

        # ============================================================
        # ПАРАМЕТРЫ СОБЫТИЯ (приходят из каталога, см. find_event)
        # ============================================================

        origin = UTCDateTime(event["origin_time"])

        # ============================================================
        # ОБРАБОТКА ТРАСС
        # ============================================================

        for tr in stream:
            try:
                # ----------------------------------------------------
                # Удаляем инструментальный отклик
                # ----------------------------------------------------

                if inventory is None:
                    raise RuntimeError("нет метаданных с откликами")

                # Предфильтр (косинусная трапеция) не даёт деконволюции раздувать шум
                # на очень низких частотах и у частоты Найквиста. Короткий тейпер (1%),
                # чтобы не занижать начало записи, где позже оценивается шум.
                nyquist = tr.stats.sampling_rate / 2.0
                pre_filt = (0.02, 0.05, 0.8 * nyquist, 0.95 * nyquist)

                tr.remove_response(
                    inventory=inventory,
                    output="VEL",
                    pre_filt=pre_filt,
                    zero_mean=True,
                    taper=True,
                    taper_fraction=0.01
                )

                # ----------------------------------------------------
                # Сохраняем координаты станции в SAC
                # ----------------------------------------------------

                tr.stats.sac = {}

                coords = None
                if inventory is not None:
                    try:
                        coords = inventory.get_coordinates(
                            tr.id, datetime=tr.stats.starttime)
                    except Exception:
                        coords = None

                if coords:
                    tr.stats.sac.stla = coords["latitude"]
                    tr.stats.sac.stlo = coords["longitude"]
                    tr.stats.sac.stel = coords["elevation"]
                else:
                    print(f"    Нет координат для {tr.id}")
                    tr.stats.sac.stla = SACConfig.UNDEFINED_VALUE
                    tr.stats.sac.stlo = SACConfig.UNDEFINED_VALUE
                    tr.stats.sac.stel = SACConfig.UNDEFINED_VALUE

                # ----------------------------------------------------
                # Сохраняем информацию о событии в SAC
                # ----------------------------------------------------

                tr.stats.sac.evla = event["latitude"]
                tr.stats.sac.evlo = event["longitude"]
                tr.stats.sac.evdp = event["depth_km"]
                tr.stats.sac.mag = event["magnitude"]

                # Время события относительно начала записи (SAC: o)
                tr.stats.sac.o = float(origin - tr.stats.starttime)
                tr.stats.sac.b = 0.0
                tr.stats.sac.e = tr.stats.delta * tr.stats.npts

                # ----------------------------------------------------
                # Сохраняем SAC
                # ----------------------------------------------------

                filename = (
                    f"{tr.id}."
                    f"{tr.stats.starttime.strftime('%Y%m%dT%H%M%S')}.sac"
                )

                filepath = self.output_dir / filename

                tr.write(str(filepath), format="SAC")

                # ----------------------------------------------------
                # Формируем Record
                # ----------------------------------------------------

                record = self._extract_record(tr)
                record["arrivals"] = self._compute_arrivals(
                    event, origin, record, tr.stats.starttime)
                records.append(record)

                print(f"    Сохранено: {filename}")

            except Exception as e:
                import traceback
                print(f"    Ошибка обработки {tr.id}: {e}")
                traceback.print_exc()

        print(f"    Всего обработано: {len(records)} записей")

        # ============================================================
        # ФИНАЛЬНАЯ СТРУКТУРА
        # ============================================================

        return {
            "event": event,
            "records": records
        }

    # ============================================================================
    # ЭТАП 3: ПАРСИНГ СУЩЕСТВУЮЩИХ SAC ФАЙЛОВ
    # ============================================================================

    def parse_existing_sac_files(self, sac_dir: str) -> Dict[str, Any]:
        """
        Парсит существующие SAC-файлы и формирует единую структуру события.
        """

        print(f"[Парсинг] SAC-файлы из {sac_dir}...")

        sac_dir = Path(sac_dir)
        records = []

        # Ищем во вложенных папках тоже: после распаковки архива файлы часто лежат в подпапках
        sac_files = sorted(p for p in sac_dir.rglob("*")
                           if p.is_file() and p.suffix.lower() == ".sac")

        if not sac_files:
            print("    SAC файлы не найдены!")

            return {
                "event": {},
                "records": []
            }

        print(f"    Найдено файлов: {len(sac_files)}")

        event = None
        event_origin = None

        print("    Внимание: единицы амплитуд берутся из самих файлов. Если отклик приборов "
              "не снят, амплитуды разных станций сравнивать нельзя.")

        for sac_file in sac_files:
            try:
                st = read(str(sac_file))
                tr = st[0]

                # Получаем данные события только один раз
                if event is None:
                    event = self._extract_event_metadata(tr)
                    if event.get("origin_time"):
                        event_origin = UTCDateTime(event["origin_time"])

                # Получаем данные конкретной записи
                record = self._extract_record(tr)

                # Времена вступлений считаем, если в заголовке есть время и положение очага
                if event_origin is not None:
                    record["arrivals"] = self._compute_arrivals(
                        event, event_origin, record, tr.stats.starttime)

                records.append(record)

                print(f"    Парсинг: {sac_file.name}")

            except Exception as e:
                print(f"    Ошибка парсинга {sac_file.name}: {e}")

        print(f"    Всего обработано записей: {len(records)}")

        return {
            "event": event or {},
            "records": records
        }

    def _extract_sac_metadata(self, trace, filepath: Path) -> Dict[str, Any]:
        """
        Извлекает метаданные из Obspy Trace

        Args:
            trace: Obspy Trace объект
            filepath: путь к файлу

        Returns:
            Словарь с метаданными
        """
        metadata = {
            'filename': filepath.name,
            'filepath': str(filepath),
            'network': trace.stats.network,
            'station': trace.stats.station,
            'location': trace.stats.location,
            'channel': trace.stats.channel,
            'starttime': str(trace.stats.starttime),
            'sampling_rate': trace.stats.sampling_rate,
            'npts': trace.stats.npts,
            'delta': trace.stats.delta,
        }

        # Извлекаем SAC заголовок если есть
        if hasattr(trace.stats, 'sac'):
            sac = trace.stats.sac

            # Координаты станции
            metadata.update({
                'stla': sac.stla if sac.stla != SACConfig.UNDEFINED_VALUE else None,
                'stlo': sac.stlo if sac.stlo != SACConfig.UNDEFINED_VALUE else None,
                'stel': sac.stel if sac.stel != SACConfig.UNDEFINED_VALUE else None,
            })

            # Координаты события
            metadata.update({
                'evla': sac.evla if hasattr(sac, 'evla') and sac.evla != SACConfig.UNDEFINED_VALUE else None,
                'evlo': sac.evlo if hasattr(sac, 'evlo') and sac.evlo != SACConfig.UNDEFINED_VALUE else None,
                'evdp': sac.evdp if hasattr(sac, 'evdp') else None,
                'mag': sac.mag if hasattr(sac, 'mag') else None,
            })

            # Временные параметры
            metadata.update({
                'sac_o': sac.o if hasattr(sac, 'o') else None,
                'sac_b': sac.b if hasattr(sac, 'b') else None,
                'sac_e': sac.e if hasattr(sac, 'e') else None,
            })

        # Добавляем первые N точек данных для предпросмотра
        metadata['data_preview'] = trace.data.tolist() if len(trace.data) > 0 else []

        return metadata

    def _extract_event_metadata(self, trace) -> Dict[str, Any]:
        """
        Извлекает параметры сейсмического события из SAC-заголовка.

        Args:
            trace: Obspy Trace объект

        Returns:
            Словарь с параметрами события
        """

        event = {
            "origin_time": None,
            "latitude": None,
            "longitude": None,
            "depth_km": None,
            "magnitude": None
        }

        if not hasattr(trace.stats, "sac"):
            return event

        sac = trace.stats.sac

        if hasattr(sac, "evla") and sac.evla != SACConfig.UNDEFINED_VALUE:
            event["latitude"] = sac.evla

        if hasattr(sac, "evlo") and sac.evlo != SACConfig.UNDEFINED_VALUE:
            event["longitude"] = sac.evlo

        if hasattr(sac, "evdp") and sac.evdp != SACConfig.UNDEFINED_VALUE:
            event["depth_km"] = sac.evdp

        if hasattr(sac, "mag") and sac.mag != SACConfig.UNDEFINED_VALUE:
            event["magnitude"] = sac.mag

        # Время в очаге: опорное время записи + o (секунды)
        if hasattr(sac, "o") and sac.o != SACConfig.UNDEFINED_VALUE:
            try:
                reference_time = trace.stats.starttime - float(getattr(sac, "b", 0.0))
                event["origin_time"] = str(reference_time + float(sac.o))
            except Exception:
                pass

        return event

    def _extract_record(self, trace) -> Dict[str, Any]:
        """
        Извлекает данные одной сейсмической записи.

        Одна запись = одна станция/канал + соответствующий временной ряд.
        """
        station_latitude = None
        station_longitude = None

        if hasattr(trace.stats, "coordinates"):
            station_latitude = trace.stats.coordinates.latitude
            station_longitude = trace.stats.coordinates.longitude
        elif hasattr(trace.stats, "sac"):
            lat = trace.stats.sac.get("stla")
            lon = trace.stats.sac.get("stlo")
            if lat is not None and lat != SACConfig.UNDEFINED_VALUE:
                station_latitude = lat
            if lon is not None and lon != SACConfig.UNDEFINED_VALUE:
                station_longitude = lon
        else:
            station_latitude = None
            station_longitude = None

        return {
            "network": trace.stats.network,
            "station": trace.stats.station,
            "location": trace.stats.location,
            "channel": trace.stats.channel,

            "station_latitude": station_latitude,
            "station_longitude": station_longitude,

            "signal": {
                "start_time": str(trace.stats.starttime),
                "sampling_rate": trace.stats.sampling_rate,
                "samples": trace.data.tolist()
            }
        }

    # ============================================================================
    # СЕРИАЛИЗАЦИЯ РЕЗУЛЬТАТОВ
    # ============================================================================

    def _convert_numpy_types(self, obj):
        """Рекурсивно конвертирует numpy типы в стандартные Python типы"""
        if isinstance(obj, dict):
            return {k: self._convert_numpy_types(v) for k, v in obj.items()}
        elif isinstance(obj, list):
            return [self._convert_numpy_types(item) for item in obj]
        elif isinstance(obj, np.generic):
            return obj.item()
        elif isinstance(obj, np.ndarray):
            return obj.tolist()
        elif hasattr(obj, 'dtype'):
            try:
                return float(obj)
            except:
                return str(obj)
        else:
            return obj

    def save_to_optimized_json(self,
                               event_data: Dict[str, Any],
                               output_name: str = "seismic_event",
                               include_data_samples: int = 10_000_000) -> str:
        """
        Сохраняет данные сейсмического события в оптимизированный JSON.

        Args:
            event_data:
                Словарь структуры:
                {
                    "event": {...},
                    "records": [...]
                }

            output_name:
                Имя выходного файла без расширения.

            include_data_samples:
                Максимальное количество отсчётов,
                сохраняемых для каждой записи.

        Returns:
            Путь к сжатому JSON-файлу.
        """

        print("[Сериализация] Сохранение данных события...")

        event = event_data["event"]
        records = event_data["records"]

        optimized_records = []

        for record in records:

            # --------------------------------------------------------
            # Копируем метаданные записи
            # --------------------------------------------------------

            optimized_record = {
                "network": record["network"],
                "station": record["station"],
                "location": record["location"],
                "channel": record["channel"],

                "station_latitude": record["station_latitude"],
                "station_longitude": record["station_longitude"],

                "arrivals": record.get("arrivals"),

                "signal": {
                    "start_time": record["signal"]["start_time"],
                    "sampling_rate": record["signal"]["sampling_rate"]
                }
            }

            # --------------------------------------------------------
            # Сжатие данных сигнала
            # --------------------------------------------------------

            if include_data_samples > 0:
                samples = record["signal"]["samples"]

                data_array = np.array(
                    samples[:include_data_samples],
                    dtype=np.float32
                )

                data_bytes = data_array.tobytes()

                compressed = zlib.compress(
                    data_bytes,
                    level=6
                )

                optimized_record["signal"]["samples_b64"] = (
                    base64.b64encode(compressed)
                    .decode("ascii")
                )

            optimized_records.append(optimized_record)

        # ------------------------------------------------------------
        # Финальная структура
        # ------------------------------------------------------------

        result = {
            "format_version": "2.0",

            "event": event,

            "records": optimized_records,

            "total_records": len(optimized_records),

            "compression": "float32+zlib+base64"
        }

        # ------------------------------------------------------------
        # JSON
        # ------------------------------------------------------------

        result_clean = self._convert_numpy_types(result)

        json_str = json.dumps(
            result_clean,
            separators=(",", ":")
        )

        # ------------------------------------------------------------
        # Сжатие JSON
        # ------------------------------------------------------------

        compressed_json = zlib.compress(
            json_str.encode("utf-8"),
            level=9
        )

        output_path = (
                self.output_dir /
                f"{output_name}.json.z"
        )

        with open(output_path, "wb") as f:
            f.write(compressed_json)

        original_size = len(
            json_str.encode("utf-8")
        )

        compressed_size = len(compressed_json)

        print(
            f"    Сохранено в: {output_path}"
        )

        print(
            f"    Размер: {compressed_size:,} bytes "
            f"(сжатие {compressed_size / original_size * 100:.1f}%)"
        )

        return str(output_path)

    def save_to_msgpack(self,
                        metadata_list: List[Dict[str, Any]],
                        output_name: str = "sac_metadata") -> str:
        """
        Сохраняет метаданные в MessagePack (бинарный формат)

        Args:
            metadata_list: список метаданных
            output_name: имя выходного файла

        Returns:
            Путь к сохраненному файлу
        """
        print(f"[Сериализация] Сохранение в MessagePack...")

        # Подготавливаем данные
        packed_data = {
            'files': metadata_list,
            'total': len(metadata_list),
            'timestamp': str(UTCDateTime.now())
        }

        # Сериализуем в MessagePack
        packed = msgpack.packb(packed_data, use_bin_type=True)

        # Сжимаем
        compressed = zlib.compress(packed, level=9)

        # Сохраняем
        output_path = self.output_dir / f"{output_name}.msgpack.z"
        with open(output_path, 'wb') as f:
            f.write(compressed)

        print(f"    Сохранено в: {output_path}")
        print(f"    Размер: {len(compressed):,} bytes")

        return str(output_path)


# ============================================================================
# ФУНКЦИИ ДЛЯ ВЫЗОВА ИЗ C#
# ============================================================================

def download_and_process_event(event_time: str,
                               duration: int = 3600,
                               output_dir: str = None,
                               pre_seconds: int = SACConfig.PRE_EVENT_SECONDS,
                               search_minutes: int = SACConfig.EVENT_SEARCH_MINUTES,
                               min_magnitude: float = SACConfig.EVENT_MIN_MAGNITUDE,
                               client_name: str = None,
                               network: str = SACConfig.DEFAULT_NETWORK,
                               channels: str = None,
                               station: str = "*") -> str:
    """
    Скачивает и обрабатывает данные сейсмического события.

    Args:
        event_time: примерное время события "YYYY-MM-DDTHH:MM:SS" (UTC);
                    точное время в очаге берётся из каталога
        duration: сколько секунд записи брать ПОСЛЕ события
        output_dir: папка для сохранения результатов
        client_name: FDSN-центр данных (RESIF, IRIS, GFZ, ...)
        network: коды сетей через запятую или *
        channels: маски каналов, например BH? или BH?,HH?

    Returns:
        Путь к сжатому JSON-файлу с результатами
    """

    processor = SACDataProcessor(client_name=client_name, output_dir=output_dir)

    # Скачиваем и формируем структуру события
    event_data = processor.download_event_data(
        event_time=event_time,
        duration_seconds=duration,
        pre_seconds=pre_seconds,
        search_minutes=search_minutes,
        min_magnitude=min_magnitude,
        network=(network or SACConfig.DEFAULT_NETWORK).replace(" ", ""),
        station=(station or "*").replace(" ", ""),
        channel=channels
    )

    # Сохраняем событие
    result_file = processor.save_to_optimized_json(
        event_data
    )

    return result_file


def process_existing_sac_files(sac_dir: str, output_dir: str = None) -> str:
    """
    Парсит существующие SAC файлы.

    Args:
        sac_dir: папка с SAC файлами ИЛИ путь к zip-архиву с ними
        output_dir: папка для сохранения результатов

    Returns:
        Путь к JSON-файлу с результатами
    """

    processor = SACDataProcessor(output_dir=output_dir)

    source = Path(sac_dir)

    if source.is_file() and source.suffix.lower() == ".zip":
        # Архив распаковываем во временную папку, которая удаляется после разбора
        print(f"[Архив] Распаковка {source.name}...")
        with tempfile.TemporaryDirectory(prefix="sacfetch_") as tmp:
            with zipfile.ZipFile(source) as archive:
                archive.extractall(tmp)
            event_data = processor.parse_existing_sac_files(tmp)
    else:
        # Парсим SAC-файлы из папки
        event_data = processor.parse_existing_sac_files(sac_dir)

    # Сохраняем результат
    if event_data["records"]:
        result_file = processor.save_to_optimized_json(event_data)
        return result_file

    return ""


# ============================================================================
# ОТЧЁТ О ПОКРЫТИИ ПЛОЩАДКИ: СОБЫТИЯ ПО АЗИМУТУ И СТАНЦИИ В РАДИУСЕ
# ============================================================================
# Работает только по метаданным (каталог событий и списки станций),
# волновые формы не скачивает.

# Приблизительные координаты площадок, при необходимости уточните
SITE_PRESETS = {
    "fukushima": ("АЭС Фукусима-1 (Япония)", 37.42, 141.03),
    "bushehr": ("АЭС Бушер (Иран)", 28.83, 50.89),
    "el-dabaa": ("АЭС Эль-Дабаа (Египет)", 31.03, 28.47),
}

# Первые восемь покрывают Европу, Средиземноморье и мир, остальные региональные:
# Калифорния (NCEDC, SCEDC), Новая Зеландия (GEONET), Тайвань (IESDMC)
DEFAULT_STATION_CENTERS = ["IRIS", "GFZ", "ORFEUS", "KOERI", "ETH", "INGV", "NOA", "RESIF",
                           "NCEDC", "SCEDC", "GEONET", "IESDMC"]
STATION_RADIUS_STEPS_KM = [25, 50, 100, 200, 300]


def _parse_rings(text: str):
    """'100-300:4.5,300-1000:5.5' -> [(100.0, 300.0, 4.5), (300.0, 1000.0, 5.5)]"""
    rings = []
    for part in text.split(","):
        part = part.strip()
        if not part:
            continue
        span, magnitude = part.split(":")
        rmin, rmax = span.split("-")
        rings.append((float(rmin), float(rmax), float(magnitude)))
    if not rings:
        raise ValueError("Не заданы кольца поиска событий (--rings)")
    return rings


def _sector_index(azimuth: float, n_sectors: int) -> int:
    """Секторы центрированы на 0, 360/n, ...: для n=4 это С, В, Ю, З."""
    width = 360.0 / n_sectors
    return int(((azimuth + width / 2.0) % 360.0) // width)


def _sector_label(index: int, n_sectors: int) -> str:
    if n_sectors == 4:
        return ["С", "В", "Ю", "З"][index]
    return f"{index * 360.0 / n_sectors:.0f}°"


def _largest_gap(azimuths) -> float:
    """Наибольший азимутальный разрыв между событиями, градусы.
    Если он меньше 180, площадка лежит внутри выпуклой оболочки событий."""
    if len(azimuths) < 3:
        return 360.0
    a = sorted(azimuths)
    gaps = [a[i + 1] - a[i] for i in range(len(a) - 1)]
    gaps.append(360.0 - a[-1] + a[0])
    return max(gaps)


def _fetch_catalog_events(lat, lon, rings, start, end):
    events = []

    for ring_number, (rmin, rmax, mmin) in enumerate(rings):
        print(f"    Кольцо {rmin:.0f}-{rmax:.0f} км, M>={mmin}: запрос каталога...")

        found = None
        last_error = None

        for name in SACConfig.EVENT_CLIENTS:
            try:
                found = _make_client(name).get_events(
                    latitude=lat,
                    longitude=lon,
                    minradius=rmin / SACConfig.KM_PER_DEGREE,
                    maxradius=rmax / SACConfig.KM_PER_DEGREE,
                    starttime=start,
                    endtime=end,
                    minmagnitude=mmin)
                break
            except FDSNNoDataException:
                found = []
                break
            except Exception as e:
                last_error = e

        if found is None:
            print(f"        Не удалось получить события: {last_error}")
            continue

        added = 0
        for ev in found:
            origin = ev.preferred_origin() or (ev.origins[0] if ev.origins else None)
            mag = ev.preferred_magnitude() or (ev.magnitudes[0] if ev.magnitudes else None)

            if origin is None or origin.latitude is None or origin.longitude is None:
                continue

            distance_m, azimuth, _ = gps2dist_azimuth(lat, lon, origin.latitude, origin.longitude)
            distance_km = distance_m / 1000.0

            # Кольцо определяем по рассчитанному расстоянию
            if not (rmin <= distance_km < rmax):
                continue

            events.append({
                "time": str(origin.time),
                "latitude": origin.latitude,
                "longitude": origin.longitude,
                "depth_km": (origin.depth or 0.0) / 1000.0,
                "magnitude": mag.mag if mag is not None else None,
                "distance_km": distance_km,
                "azimuth_deg": azimuth,
                "ring": ring_number
            })
            added += 1

        print(f"        Найдено: {added}")

    return events


def _fetch_stations(lat, lon, max_radius_km, channels, start, end, centers):
    """Возвращает {NET.STA: {...}} (с объединением по центрам) и число станций по центрам."""
    stations = {}
    per_center = {}

    for name in centers:
        print(f"    Центр {name}: запрос станций...")
        try:
            inv = _make_client(name).get_stations(
                latitude=lat,
                longitude=lon,
                maxradius=max_radius_km / SACConfig.KM_PER_DEGREE,
                channel=channels,
                starttime=start,
                endtime=end,
                level="channel")
        except FDSNNoDataException:
            per_center[name] = 0
            print("        станций нет")
            continue
        except Exception as e:
            per_center[name] = None
            print(f"        недоступен: {e}")
            continue

        count = 0
        for net in inv:
            for sta in net:
                if sta.latitude is None or sta.longitude is None:
                    continue

                key = f"{net.code}.{sta.code}"
                entry = stations.setdefault(key, {
                    "network": net.code,
                    "station": sta.code,
                    "latitude": sta.latitude,
                    "longitude": sta.longitude,
                    "centers": set(),
                    "channels": set()
                })
                entry["centers"].add(name)
                count += 1

                for cha in sta.channels:
                    # Время храним числом: UTCDateTime нельзя класть в множество
                    # (у него в obspy некорректный __hash__)
                    entry["channels"].add((
                        cha.location_code, cha.code,
                        cha.start_date.timestamp if cha.start_date else None,
                        cha.end_date.timestamp if cha.end_date else None,
                        float(cha.sample_rate or 0.0)))

        per_center[name] = count
        print(f"        станций: {count}")

    for entry in stations.values():
        distance_m, _, _ = gps2dist_azimuth(lat, lon, entry["latitude"], entry["longitude"])
        entry["distance_km"] = distance_m / 1000.0

    return stations, per_center


def _has_three_components(components) -> bool:
    return ("Z" in components
            and bool(components & {"N", "1"})
            and bool(components & {"E", "2"}))


def _station_usable_ever(entry, min_fs: float) -> bool:
    """Есть ли у станции хотя бы один трёхкомпонентный набор с нужной частотой дискретизации."""
    groups = {}
    for loc, code, _, _, fs in entry["channels"]:
        if fs >= min_fs:
            groups.setdefault((loc, code[:2]), set()).add(code[2])
    return any(_has_three_components(c) for c in groups.values())


def _station_available_at(entry, t, min_fs: float) -> bool:
    """Работала ли станция в момент t (число, секунды) тремя компонентами
    с нужной частотой дискретизации."""
    groups = {}
    for loc, code, start, end, fs in entry["channels"]:
        if fs < min_fs:
            continue
        if start is not None and start > t:
            continue
        if end is not None and end < t:
            continue
        groups.setdefault((loc, code[:2]), set()).add(code[2])
    return any(_has_three_components(c) for c in groups.values())


def _station_period(entry):
    """Первое начало и последний конец работы каналов станции (секунды) или None,
    если станция работает до сих пор."""
    starts = [c[2] for c in entry["channels"] if c[2] is not None]
    ends = [c[3] for c in entry["channels"]]
    first = min(starts) if starts else None
    last = None if (not ends or any(e is None for e in ends)) else max(ends)
    return first, last


def _period_text(entry) -> str:
    first, last = _station_period(entry)
    a = UTCDateTime(first).year if first is not None else "?"
    b = "..." if last is None else UTCDateTime(last).year
    return f"{a}-{b}"


def run_coverage(args) -> str:
    if args.site:
        site_name, lat, lon = SITE_PRESETS[args.site]
    elif args.lat is not None and args.lon is not None:
        site_name, lat, lon = f"точка {args.lat:.3f}, {args.lon:.3f}", args.lat, args.lon
    else:
        raise ValueError("Укажите --site или --lat и --lon")

    rings = _parse_rings(args.rings)
    start = UTCDateTime(args.start)
    end = UTCDateTime(args.end) if args.end else UTCDateTime()
    n_sectors = max(3, args.sectors)
    centers = [c.strip() for c in args.centers.split(",") if c.strip()]
    max_radius = max(max(STATION_RADIUS_STEPS_KM), args.station_radius)

    print(f"=== Покрытие площадки: {site_name} ({lat:.4f}, {lon:.4f}) ===")
    print(f"Период: {start.date} ... {end.date}")

    # ------------------------------------------------------------------
    print("[1/3] События из каталога")
    events = _fetch_catalog_events(lat, lon, rings, start, end)
    print(f"    Всего событий: {len(events)}")

    # ------------------------------------------------------------------
    print("[2/3] Станции")
    stations, per_center = _fetch_stations(
        lat, lon, max_radius, args.channels, start, end, centers)

    near = [s for s in stations.values() if s["distance_km"] <= args.station_radius]

    # Для каждого события считаем, сколько станций из окрестности работало в его момент
    for ev in events:
        t = UTCDateTime(ev["time"]).timestamp
        ev["stations_available"] = sum(
            1 for st in near if _station_available_at(st, t, args.min_fs))
        ev["usable"] = ev["stations_available"] >= args.min_stations

    # ------------------------------------------------------------------
    print("[3/3] Сводка")
    print("")
    print(f"СТАНЦИИ (трёхкомпонентные, частота дискретизации не ниже {args.min_fs:g} Гц, "
          f"каналы {args.channels}):")
    for radius in STATION_RADIUS_STEPS_KM:
        n = sum(1 for st in stations.values()
                if st["distance_km"] <= radius and _station_usable_ever(st, args.min_fs))
        print(f"    в радиусе {radius:>3} км: {n}")
    print("    по центрам данных (все станции в радиусе "
          f"{max_radius:.0f} км, до фильтрации): "
          + ", ".join(f"{k}={'ошибка' if v is None else v}" for k, v in per_center.items()))

    print("")
    print(f"СОБЫТИЯ по секторам азимута (секторов: {n_sectors}), "
          f"подходящие = минимум {args.min_stations} станций в радиусе {args.station_radius:g} км:")

    sector_summary = []
    for i in range(n_sectors):
        in_sector = [e for e in events if _sector_index(e["azimuth_deg"], n_sectors) == i]
        usable = [e for e in in_sector if e["usable"]]
        best = max(usable, key=lambda e: e["magnitude"] or 0.0) if usable else None

        label = _sector_label(i, n_sectors)
        line = f"    {label:>4}: всего {len(in_sector):>4}, подходящих {len(usable):>4}"
        if best:
            line += (f"; сильнейшее: M{best['magnitude']:.1f}, {best['time'][:10]}, "
                     f"{best['distance_km']:.0f} км, станций {best['stations_available']}")
        print(line)

        sector_summary.append({
            "sector": label,
            "total": len(in_sector),
            "usable": len(usable),
            "best": best
        })

    print("")
    print("СОБЫТИЯ по кольцам расстояния (всего / подходящих):")
    for i, (r0, r1, m0) in enumerate(rings):
        in_ring = [e for e in events if e["ring"] == i]
        print(f"    {r0:>5.0f}-{r1:<5.0f} км, M>={m0:g}: {len(in_ring)} / "
              f"{sum(1 for e in in_ring if e['usable'])}")

    gap_all = _largest_gap([e["azimuth_deg"] for e in events])
    gap_usable = _largest_gap([e["azimuth_deg"] for e in events if e["usable"]])

    def verdict(gap):
        return "площадка внутри оболочки событий" if gap < 180.0 else "площадка вне оболочки событий"

    print("")
    print("АЗИМУТАЛЬНОЕ ПОКРЫТИЕ (наибольший разрыв между событиями):")
    print(f"    все события:        {gap_all:.0f}° ({verdict(gap_all)})")
    print(f"    подходящие события: {gap_usable:.0f}° ({verdict(gap_usable)})")

    print("")
    print(f"БЛИЖАЙШИЕ СТАНЦИИ (радиус {max_radius:.0f} км; пригодна = 3 компоненты "
          f"и частота не ниже {args.min_fs:g} Гц):")
    for st in sorted(stations.values(), key=lambda x: x["distance_km"])[:30]:
        fs_max = max((c[4] for c in st["channels"]), default=0.0)
        usable_text = "пригодна" if _station_usable_ever(st, args.min_fs) else "не пригодна"
        print(f"    {st['network']}.{st['station']:<6} {st['distance_km']:>6.1f} км, "
              f"до {fs_max:g} Гц, {_period_text(st)}, {usable_text}, "
              f"центры: {','.join(sorted(st['centers']))}")
    if len(stations) > 30:
        print(f"    ... и ещё {len(stations) - 30} (полный список в JSON)")

    # ------------------------------------------------------------------
    out_dir = Path(args.out)
    out_dir.mkdir(parents=True, exist_ok=True)
    safe_name = args.site or f"{lat:.2f}_{lon:.2f}"
    result_path = out_dir / f"coverage_{safe_name}.json"

    def default(o):
        if isinstance(o, set):
            return sorted(o)
        return str(o)

    with open(result_path, "w", encoding="utf-8") as f:
        json.dump({
            "site": {"name": site_name, "latitude": lat, "longitude": lon},
            "parameters": {k: v for k, v in vars(args).items() if k != "mode"},
            "stations_per_center": per_center,
            "stations_near": [
                {k: v for k, v in st.items() if k != "channels"} for st in near
            ],
            "stations": [
                {
                    "network": st["network"],
                    "station": st["station"],
                    "latitude": st["latitude"],
                    "longitude": st["longitude"],
                    "distance_km": st["distance_km"],
                    "centers": sorted(st["centers"]),
                    "max_sampling_rate": max((c[4] for c in st["channels"]), default=0.0),
                    "usable": _station_usable_ever(st, args.min_fs),
                    "first_year": (UTCDateTime(_station_period(st)[0]).year
                                   if _station_period(st)[0] is not None else None),
                    "last_year": (UTCDateTime(_station_period(st)[1]).year
                                  if _station_period(st)[1] is not None else None)
                }
                for st in sorted(stations.values(), key=lambda x: x["distance_km"])
            ],
            "events": events,
            "sectors": sector_summary,
            "largest_gap_all_deg": gap_all,
            "largest_gap_usable_deg": gap_usable
        }, f, ensure_ascii=False, indent=2, default=default)

    return str(result_path)


# ============================================================================
# ПАКЕТНАЯ ЗАГРУЗКА НЕЗАВИСИМЫХ СОБЫТИЙ ВОКРУГ ПЛОЩАДКИ
# ============================================================================
# Ищет события в каталоге вокруг точки (кольца расстояния и магнитуды), убирает
# афтершоки и для каждого события скачивает только нужные станции короткими окнами.
# Можно прерывать и запускать заново: готовые события пропускаются.

def _parse_iso(text: str):
    return _dt.fromisoformat(text.replace("Z", "")[:19])


def _decluster(events, days: float, az_tol: float):
    """Из серии (в пределах days суток и az_tol градусов по азимуту)
    оставляется сильнейшее событие."""
    picked = []
    for e in sorted(events, key=lambda e: -(e["magnitude"] or 0.0)):
        t = _parse_iso(e["time"])
        same_series = False
        for p in picked:
            gap_days = abs((t - _parse_iso(p["time"])).total_seconds()) / 86400.0
            gap_az = abs(((e["azimuth_deg"] - p["azimuth_deg"] + 180.0) % 360.0) - 180.0)
            if gap_days <= days and gap_az <= az_tol:
                same_series = True
                break
        if not same_series:
            picked.append(e)
    return sorted(picked, key=lambda e: e["time"])


def _batch_dir_name(e) -> str:
    return f'{_parse_iso(e["time"]):%Y%m%d_%H%M}_M{e["magnitude"]:.1f}'


def run_batch(args) -> str:
    if args.year_to < args.year_from:
        raise ValueError("Год окончания меньше года начала")

    rings = _parse_rings(args.rings)
    start = UTCDateTime(f"{args.year_from}-01-01")
    end = min(UTCDateTime(f"{args.year_to + 1}-01-01"), UTCDateTime())

    out_root = Path(args.out)
    out_root.mkdir(parents=True, exist_ok=True)

    print(f"=== Пакетная загрузка: площадка ({args.lat:.4f}, {args.lon:.4f}), "
          f"{args.year_from}-{args.year_to} ===")
    print("[1/2] Поиск событий в каталоге")
    catalog = [e for e in _fetch_catalog_events(args.lat, args.lon, rings, start, end)
               if e["magnitude"] is not None]
    events = _decluster(catalog, args.decluster_days, args.decluster_az)

    if args.max:
        events = sorted(events, key=lambda e: -e["magnitude"])[: args.max]
        events.sort(key=lambda e: e["time"])

    print(f"Найдено в каталоге: {len(catalog)}; независимых событий (без афтершоков): {len(events)}")
    if not events:
        raise ValueError("По заданным условиям событий не найдено. "
                         "Проверьте координаты, кольца (км:M) и годы.")

    print(f'{"Папка":<20}{"время UTC":<22}{"M":>5}{"км":>6}{"азимут":>8}{"глуб,км":>9}')
    for e in events:
        print(f'{_batch_dir_name(e):<20}{e["time"][:19]:<22}{e["magnitude"]:>5.1f}'
              f'{e["distance_km"]:>6.0f}{e["azimuth_deg"]:>8.0f}{e["depth_km"]:>9.1f}')

    if args.dry_run:
        print("\n(Пробный режим: ничего не скачивается)")
        return str(out_root)

    print("\n[2/2] Загрузка записей")
    summary = []
    for number, e in enumerate(events, 1):
        name = _batch_dir_name(e)
        event_dir = out_root / name
        result_file = event_dir / "seismic_event.json.z"
        nodata_marker = out_root / f"{name}.nodata"

        print(f"\n[{number}/{len(events)}] {name}: M{e['magnitude']:.1f}, "
              f"{e['distance_km']:.0f} км, азимут {e['azimuth_deg']:.0f}°", flush=True)

        if result_file.exists():
            print("    уже скачано, пропуск")
            summary.append((name, e, "пропущено (уже есть)", ""))
            continue

        if nodata_marker.exists() and not args.retry_failed:
            print("    раньше не было данных, пропуск")
            summary.append((name, e, "пропущено (нет данных)", ""))
            continue

        try:
            download_and_process_event(
                e["time"][:19], args.duration, str(event_dir),
                pre_seconds=args.pre,
                search_minutes=1,
                min_magnitude=4.0,
                client_name=args.client,
                network=args.network,
                channels=args.channels,
                station=args.stations)

            if result_file.exists():
                print("    готово")
                summary.append((name, e, "ОК", ""))
            else:
                print("    сбой: результат не создан")
                summary.append((name, e, "сбой", "результат не создан"))

        except FDSNNoDataException:
            print("    нет данных у выбранных станций за это время")
            nodata_marker.write_text("no data", encoding="utf-8")
            summary.append((name, e, "нет данных", ""))

        except Exception as ex:
            reason = str(ex).strip().replace("\n", " ")[:160]
            print(f"    сбой: {reason}")
            summary.append((name, e, "сбой", reason))

        # пустая папка после неудачи только мешает
        try:
            if event_dir.exists() and not any(event_dir.iterdir()):
                event_dir.rmdir()
        except OSError:
            pass

    summary_file = out_root / "batch_summary.csv"
    with open(summary_file, "w", newline="", encoding="utf-8-sig") as f:
        w = csv.writer(f, delimiter=";")
        w.writerow(["folder", "time_utc", "magnitude", "distance_km", "azimuth_deg", "status", "note"])
        for name, e, status, note in summary:
            w.writerow([name, e["time"][:19], e["magnitude"], f'{e["distance_km"]:.0f}',
                        f'{e["azimuth_deg"]:.0f}', status, note])

    ok = sum(1 for s_ in summary if s_[2] in ("ОК", "пропущено (уже есть)"))
    print(f"\nИтог: готово {ok} из {len(summary)}. Сводка: {summary_file}")

    return str(out_root)


def main():
    # Русские буквы в консоли и в канале связи с C# должны быть в UTF-8
    sys.stdout.reconfigure(encoding="utf-8")
    sys.stderr.reconfigure(encoding="utf-8")

    parser = argparse.ArgumentParser(description="Сейсмические данные -> .json.z")
    sub = parser.add_subparsers(dest="mode", required=True)

    # Режим 1: разобрать папку с готовыми SAC-файлами
    p_dir = sub.add_parser("sac-dir", help="разобрать папку с SAC-файлами")
    p_dir.add_argument("--dir", required=True,
                       help="папка с .sac файлами (включая вложенные) или zip-архив")
    p_dir.add_argument("--out", required=True, help="папка для результата")

    # Режим 3: отчёт о покрытии площадки (только метаданные, ничего не скачивает)
    p_cov = sub.add_parser("coverage", help="события по азимуту и станции вокруг площадки")
    p_cov.add_argument("--site", choices=sorted(SITE_PRESETS), help="готовая площадка")
    p_cov.add_argument("--lat", type=float, help="широта площадки")
    p_cov.add_argument("--lon", type=float, help="долгота площадки")
    p_cov.add_argument("--rings", default="100-300:4.5,300-1000:5.5,1000-3000:6.5",
                       help="кольца поиска событий: от-до км:мин.магнитуда, через запятую")
    p_cov.add_argument("--start", default="2000-01-01", help="начало периода")
    p_cov.add_argument("--end", default=None, help="конец периода (по умолчанию сегодня)")
    p_cov.add_argument("--sectors", type=int, default=4, help="число секторов азимута")
    p_cov.add_argument("--station-radius", type=float, default=100.0,
                       help="радиус окрестности площадки для станций, км")
    p_cov.add_argument("--min-stations", type=int, default=3,
                       help="минимум станций в окрестности для подходящего события")
    p_cov.add_argument("--min-fs", type=float, default=25.0,
                       help="минимальная частота дискретизации станции, Гц")
    p_cov.add_argument("--channels", default="BH?,HH?,EH?,HN?", help="маски каналов")
    p_cov.add_argument("--centers", default=",".join(DEFAULT_STATION_CENTERS),
                       help="центры данных для поиска станций, через запятую")
    p_cov.add_argument("--out", required=True, help="папка для результата")

    # Режим 2: скачать событие с FDSN-сервера по времени
    p_dl = sub.add_parser("download", help="скачать событие по времени")
    p_dl.add_argument("--time", required=True,
                      help="примерное время события YYYY-MM-DDTHH:MM:SS (UTC)")
    p_dl.add_argument("--duration", type=int, default=3600,
                      help="секунд записи после события")
    p_dl.add_argument("--pre", type=int, default=SACConfig.PRE_EVENT_SECONDS,
                      help="секунд записи до события (для оценки шума)")
    p_dl.add_argument("--search-minutes", type=int, default=SACConfig.EVENT_SEARCH_MINUTES,
                      help="поиск события в каталоге: ± минут от --time")
    p_dl.add_argument("--min-mag", type=float, default=SACConfig.EVENT_MIN_MAGNITUDE,
                      help="минимальная магнитуда при поиске")
    p_dl.add_argument("--client", default=SACConfig.DEFAULT_CLIENT,
                      help="FDSN-центр данных: RESIF, IRIS, GFZ, ORFEUS, ETH, INGV, KOERI, ...")
    p_dl.add_argument("--network", default=SACConfig.DEFAULT_NETWORK,
                      help="коды сетей через запятую (например IU,II) или *")
    p_dl.add_argument("--station", default="*",
                      help="коды станций через запятую (например DCD,DPD) или *")
    p_dl.add_argument("--channels", default=SACConfig.DEFAULT_CHANNELS,
                      help="маски каналов, например BH? или BH?,HH?")
    p_dl.add_argument("--out", required=True, help="папка для результата")

    # Режим 4: пакетная загрузка независимых событий вокруг площадки
    p_b = sub.add_parser("batch", help="скачать независимые события вокруг площадки")
    p_b.add_argument("--lat", type=float, required=True, help="широта площадки")
    p_b.add_argument("--lon", type=float, required=True, help="долгота площадки")
    p_b.add_argument("--rings", default="100-300:4.5,300-500:5.5",
                     help="кольца поиска событий: от-до км:мин.магнитуда, через запятую")
    p_b.add_argument("--year-from", type=int, default=2009)
    p_b.add_argument("--year-to", type=int, default=2025)
    p_b.add_argument("--decluster-days", type=float, default=3.0,
                     help="серия афтершоков: в пределах стольких суток")
    p_b.add_argument("--decluster-az", type=float, default=40.0,
                     help="серия афтершоков: в пределах стольких градусов по азимуту")
    p_b.add_argument("--stations", default="*",
                     help="коды станций через запятую (площадочная и опорные)")
    p_b.add_argument("--client", default="NCEDC", help="FDSN-центр данных")
    p_b.add_argument("--network", default="PG", help="коды сетей через запятую")
    p_b.add_argument("--channels", default="HN?", help="маски каналов")
    p_b.add_argument("--duration", type=int, default=420, help="секунд записи после события")
    p_b.add_argument("--pre", type=int, default=300, help="секунд записи до события")
    p_b.add_argument("--max", type=int, default=0, help="ограничить число событий (0: все)")
    p_b.add_argument("--retry-failed", action="store_true",
                     help="повторить события, для которых раньше не было данных")
    p_b.add_argument("--dry-run", action="store_true", help="только показать список событий")
    p_b.add_argument("--out", required=True, help="папка, где создаются подпапки событий")

    args = parser.parse_args()

        # Относительные пути считаем от папки, откуда запустили программу
    args.out = os.path.abspath(os.path.join(ORIG_CWD, args.out))
    if args.mode == "sac-dir":
        args.dir = os.path.abspath(os.path.join(ORIG_CWD, args.dir))

    try:
        if args.mode == "sac-dir":
            result = process_existing_sac_files(args.dir, args.out)
        elif args.mode == "coverage":
            result = run_coverage(args)
        elif args.mode == "batch":
            result = run_batch(args)
        else:
            result = download_and_process_event(
                args.time, args.duration, args.out,
                pre_seconds=args.pre,
                search_minutes=args.search_minutes,
                min_magnitude=args.min_mag,
                client_name=args.client,
                network=args.network,
                channels=args.channels,
                station=args.station)
    except Exception as e:
        print(f"Ошибка: {e}", file=sys.stderr)
        sys.exit(1)

    if not result:
        print("Ошибка: данные не получены (папка пустая или нет SAC-файлов)",
              file=sys.stderr)
        sys.exit(2)

    # C# ищет именно строку, начинающуюся с RESULT:
    print(f"RESULT:{result}", flush=True)


if __name__ == "__main__":
    main()