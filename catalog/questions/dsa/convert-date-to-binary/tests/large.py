"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_date(rng):
    # Any valid date in range. Days stop at 28 so every month is valid.
    year = rng.int(1900, 2100)
    month = rng.int(1, 12)
    day = rng.int(1, 28)
    return {"date": f"{year:04d}-{month:02d}-{day:02d}"}


def january_date(rng):
    # Every date is in January, so the month's binary form is the single digit 1.
    year = rng.int(1900, 2100)
    day = rng.int(1, 28)
    return {"date": f"{year:04d}-01-{day:02d}"}
