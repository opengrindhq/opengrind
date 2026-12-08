"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_year(rng):
    # 200 random travel days of the year, with three random pass prices.
    days = sorted(rng.sample(list(range(1, 366)), 200))
    return {"days": days, "costs": [rng.int(1, 1000) for _ in range(3)]}


def full_year(rng):
    # Every day of the year is a travel day, and every pass costs the most allowed.
    return {"days": list(range(1, 366)), "costs": [1000, 1000, 1000]}


def every_other_but_three(rng):
    # All days except every third one, with a cheap week pass.
    return {"days": [d for d in range(1, 366) if d % 3 != 0], "costs": [7, 2, 1000]}
