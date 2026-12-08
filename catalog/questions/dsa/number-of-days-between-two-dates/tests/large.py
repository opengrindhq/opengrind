"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def month_days(year, month):
    if month == 2:
        leap = year % 4 == 0 and (year % 100 != 0 or year % 400 == 0)
        return 29 if leap else 28
    return 30 if month in (4, 6, 9, 11) else 31


def date_text(rng, low, high):
    year = rng.int(low, high)
    month = rng.int(1, 12)
    day = rng.int(1, month_days(year, month))
    return "%04d-%02d-%02d" % (year, month, day)


def random_pair(rng):
    return {"date1": date_text(rng, 1971, 2100), "date2": date_text(rng, 1971, 2100)}


def wide_span(rng):
    # One date near the start of the range and one near the end.
    return {"date1": date_text(rng, 1971, 1975), "date2": date_text(rng, 2096, 2100)}


def late_century(rng):
    return {"date1": date_text(rng, 2090, 2100), "date2": date_text(rng, 2090, 2100)}
