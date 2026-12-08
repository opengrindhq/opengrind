"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LENGTH = 100


def random_values(rng):
    return {"nums": [rng.int(1, 100) for _ in range(LENGTH)]}


def few_values(rng):
    # Only three distinct numbers, so nearly every position has a partner.
    return {"nums": [rng.int(1, 3) for _ in range(LENGTH)]}


def all_max(rng):
    return {"nums": [100] * LENGTH}
