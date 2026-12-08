"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300


def random_sorted(rng):
    # Three hundred sorted values, with many repeats.
    return {"head": sorted(rng.int(-100, 100) for _ in range(N))}


def all_equal_max(rng):
    # Three hundred copies of the largest value.
    return {"head": [100] * N}


def all_distinct_max(rng):
    # Every value from -100 to 100 once: the most distinct values the range allows.
    return {"head": list(range(-100, 101))}
