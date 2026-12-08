"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _is_leap(year):
    return year % 4 == 0 and (year % 100 != 0 or year % 400 == 0)


def _days_in_month(year, month):
    if month == 2:
        return 29 if _is_leap(year) else 28
    return 30 if month in (4, 6, 9, 11) else 31


def random_date_a(rng):
    year = rng.int(1900, 2019)
    month = rng.int(1, 12)
    day = rng.int(1, _days_in_month(year, month))
    return {"date": f"{year:04d}-{month:02d}-{day:02d}"}


def random_date_b(rng):
    # Recent years only, so most of these fall in leap years and after the century rule.
    year = rng.int(1990, 2019)
    month = rng.int(1, 12)
    day = rng.int(1, _days_in_month(year, month))
    return {"date": f"{year:04d}-{month:02d}-{day:02d}"}
