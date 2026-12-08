"""The clinic's wall clock. Appointments are stored and shown in the clinic's local time; timestamps (created,
cancelled, paid) are stored as UTC instants. Both are plain datetimes, so the names say which is which."""
from datetime import date, datetime, timezone
from zoneinfo import ZoneInfo

from clinic.config import clinic_settings
from clinic.config.clock import Clock, get_clock


class ClinicTime:
    def __init__(self, clock: Clock, zone: ZoneInfo):
        self.clock = clock
        self.zone = zone

    def now(self) -> datetime:
        return self.to_local(self.clock.now())

    def today(self) -> date:
        return self.now().date()

    def to_instant(self, local: datetime) -> datetime:
        return local.replace(tzinfo=self.zone).astimezone(timezone.utc).replace(tzinfo=None)

    def to_local(self, instant: datetime) -> datetime:
        return instant.replace(tzinfo=timezone.utc).astimezone(self.zone).replace(tzinfo=None)

    def start_of_day(self, day: date) -> datetime:
        """The first instant of a local day in the clinic."""
        return self.to_instant(datetime.combine(day, datetime.min.time()))


def clinic_time() -> ClinicTime:
    return ClinicTime(get_clock(), ZoneInfo(clinic_settings().zone))
