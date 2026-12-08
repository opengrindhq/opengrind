"""Everything under DEPOT in the settings, read fresh on each call so that tests can override it, and the one clock
the application reads."""
from dataclasses import dataclass
from datetime import datetime, timedelta, timezone

from django.conf import settings


@dataclass(frozen=True)
class DepotSettings:
    clock_fixed_instant: str
    token_secret: str
    token_ttl: timedelta
    reservation_hold: timedelta
    release_enabled: bool
    release_interval: timedelta
    shipping_fee_cents: int
    shipping_free_from_cents: int
    return_window_days: int
    seed: bool


def depot_settings() -> DepotSettings:
    values = settings.DEPOT
    return DepotSettings(
        clock_fixed_instant=(values.get("CLOCK_FIXED_INSTANT") or "").strip(),
        token_secret=values.get("TOKEN_SECRET") or "",
        token_ttl=values.get("TOKEN_TTL") or timedelta(hours=8),
        reservation_hold=values.get("RESERVATION_HOLD") or timedelta(minutes=30),
        release_enabled=values.get("RELEASE_ENABLED", True),
        release_interval=values.get("RELEASE_INTERVAL") or timedelta(minutes=1),
        shipping_fee_cents=values.get("SHIPPING_FEE_CENTS", 495),
        shipping_free_from_cents=values.get("SHIPPING_FREE_FROM_CENTS", 5000),
        return_window_days=values.get("RETURN_WINDOW_DAYS", 30),
        seed=values.get("SEED", True),
    )


class Clock:
    """Tells the time in UTC, as a plain datetime: the depot works in UTC throughout."""

    def now(self) -> datetime:
        raise NotImplementedError


class SystemClock(Clock):
    def now(self) -> datetime:
        return datetime.now(timezone.utc).replace(tzinfo=None)


class FixedClock(Clock):
    """A clock that never moves, for demos and tests."""

    def __init__(self, instant: datetime):
        self.instant = instant

    def now(self) -> datetime:
        return self.instant


def parse_instant(text: str) -> datetime:
    """`2027-03-15T09:00:00Z` (or with an offset) as a plain UTC datetime."""
    if text.endswith("Z"):
        text = text[:-1] + "+00:00"
    parsed = datetime.fromisoformat(text)
    if parsed.tzinfo is not None:
        parsed = parsed.astimezone(timezone.utc).replace(tzinfo=None)
    return parsed


def get_clock() -> Clock:
    fixed = depot_settings().clock_fixed_instant
    return FixedClock(parse_instant(fixed)) if fixed else SystemClock()
