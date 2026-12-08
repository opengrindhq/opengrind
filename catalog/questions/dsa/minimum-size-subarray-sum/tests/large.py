"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

COUNT = 100000
TOP_TARGET = 1000000000


def all_ones(rng):
    # Every number is 1 and the target is the largest allowed: no run reaches it, so every start is scanned.
    return {"target": TOP_TARGET, "nums": [1] * COUNT}


def max_values(rng):
    # Every number is the largest allowed: the only run that reaches the target is the whole list.
    return {"target": TOP_TARGET, "nums": [10000] * COUNT}


def random_large(rng):
    # Random values across the allowed range, and a random target up to the largest allowed.
    nums = [rng.int(1, 10000) for _ in range(COUNT)]
    return {"target": rng.int(1, TOP_TARGET), "nums": nums}
