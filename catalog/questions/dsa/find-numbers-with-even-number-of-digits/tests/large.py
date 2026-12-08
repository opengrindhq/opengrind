"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LENGTH = 500


def random_values(rng):
    return {"nums": [rng.int(1, 100_000) for _ in range(LENGTH)]}


def all_max(rng):
    return {"nums": [100_000] * LENGTH}


def narrow_range(rng):
    # Numbers of at most three digits.
    return {"nums": [rng.int(1, 999) for _ in range(LENGTH)]}
