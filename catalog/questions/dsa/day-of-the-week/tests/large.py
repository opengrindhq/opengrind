"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _is_leap(year):
    return year % 4 == 0 and (year % 100 != 0 or year % 400 == 0)


def _days_in_month(month, year):
    if month == 2:
        return 29 if _is_leap(year) else 28
    return 30 if month in (4, 6, 9, 11) else 31


def random_date(rng):
    year = rng.int(1971, 2100)
    month = rng.int(1, 12)
    day = rng.int(1, _days_in_month(month, year))
    return {"day": day, "month": month, "year": year}


def leap_feb_29(rng):
    year = 4 * rng.int(494, 524)
    return {"day": 29, "month": 2, "year": year}


def random_late(rng):
    year = rng.int(2080, 2100)
    month = rng.int(1, 12)
    day = rng.int(1, _days_in_month(month, year))
    return {"day": day, "month": month, "year": year}
