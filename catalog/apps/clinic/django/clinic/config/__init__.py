"""Everything under CLINIC in the settings, read fresh on each call so that tests can override it."""
from dataclasses import dataclass
from datetime import timedelta
from decimal import Decimal

from django.conf import settings


@dataclass(frozen=True)
class ClinicSettings:
    zone: str
    clock_fixed_instant: str
    token_secret: str
    token_ttl: timedelta
    booking_window_days: int
    late_cancel_hours: int
    no_show_fee: Decimal
    reminders_enabled: bool
    reminder_lead_time: timedelta
    reminder_interval: timedelta
    seed: bool


def clinic_settings() -> ClinicSettings:
    values = settings.CLINIC
    return ClinicSettings(
        zone=values.get("ZONE") or "UTC",
        clock_fixed_instant=(values.get("CLOCK_FIXED_INSTANT") or "").strip(),
        token_secret=values.get("TOKEN_SECRET") or "",
        token_ttl=values.get("TOKEN_TTL") or timedelta(hours=8),
        booking_window_days=values.get("BOOKING_WINDOW_DAYS", 60),
        late_cancel_hours=values.get("LATE_CANCEL_HOURS", 24),
        no_show_fee=Decimal(str(values.get("NO_SHOW_FEE", "0"))),
        reminders_enabled=values.get("REMINDERS_ENABLED", True),
        reminder_lead_time=values.get("REMINDER_LEAD_TIME") or timedelta(hours=24),
        reminder_interval=values.get("REMINDER_INTERVAL") or timedelta(minutes=15),
        seed=values.get("SEED", True),
    )
