"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def large_random(rng):
    return {"nums": [rng.int(0, 10_000) for _ in range(N)], "k": rng.int(0, 10_000)}


def large_rising(rng):
    # The numbers climb one at a time, so the best cut sits somewhere in the middle.
    return {"nums": [i for i in range(N)], "k": 5_000}


def large_flat(rng):
    # Every number at the top of the range: the spread is 0 when all move the same way.
    return {"nums": [10_000] * N, "k": 10_000}


def large_random_small_k(rng):
    return {"nums": [rng.int(0, 10_000) for _ in range(N)], "k": rng.int(0, 20)}
