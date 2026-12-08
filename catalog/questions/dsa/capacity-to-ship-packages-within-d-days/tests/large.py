"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50000


def random_fleet(rng):
    return {"weights": [rng.int(1, 500) for _ in range(N)], "days": rng.int(1, 2000)}


def heavy_one_day(rng):
    # Every package at the limit and one day: the capacity is the whole load, the largest possible answer.
    return {"weights": [500] * N, "days": 1}


def ones_half_days(rng):
    # Two packages a day for half as many days as packages.
    return {"weights": [1] * N, "days": N // 2}
