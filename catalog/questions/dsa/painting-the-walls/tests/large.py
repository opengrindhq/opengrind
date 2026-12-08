"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500


def random_mixed(rng):
    return {
        "cost": [rng.int(1, 1_000_000) for _ in range(N)],
        "time": [rng.int(1, 500) for _ in range(N)],
    }


def all_long(rng):
    # Every wall takes the longest time, so one paid wall covers the whole row.
    return {"cost": [rng.int(1, 1_000_000) for _ in range(N)], "time": [500] * N}


def all_cheap(rng):
    # Every wall is the dearest and quickest; the free painter needs half the walls to be paid.
    return {"cost": [1_000_000] * N, "time": [1] * N}


def random_odd(rng):
    # An odd wall count, so the coverage can overshoot the number of walls.
    n = 151
    return {
        "cost": [rng.int(1, 1_000_000) for _ in range(n)],
        "time": [rng.int(1, 60) for _ in range(n)],
    }
