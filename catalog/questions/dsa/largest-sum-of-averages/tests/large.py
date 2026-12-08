"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_few(rng):
    # A hundred random values, cut into only a few groups.
    return {"nums": [rng.int(1, 10_000) for _ in range(N)], "k": 3}


def random_many(rng):
    # A hundred random values, cut into many groups.
    return {"nums": [rng.int(1, 10_000) for _ in range(N)], "k": 60}


def steady_rise(rng):
    # Values climb steadily, with a little noise, so the best cut is not obvious.
    return {"nums": [100 * (i + 1) + rng.int(0, 99) for i in range(N)], "k": 25}
