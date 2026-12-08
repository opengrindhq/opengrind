"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_list(rng):
    return {"nums": [rng.int(1, 10_000) for _ in range(N)]}


def full_list(rng):
    # Every number at the limit: all of them replace to digit totals of 1, so the answer is 1.
    return {"nums": [10_000] * N}


def climbing_list(rng):
    # Values climb by 100 from 1 to 9801: every value is different and the list is increasing.
    return {"nums": [i * 100 + 1 for i in range(N)]}
