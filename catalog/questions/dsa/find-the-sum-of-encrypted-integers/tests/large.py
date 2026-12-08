"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def random_fifty(rng):
    # Fifty numbers anywhere in the allowed range.
    return {"nums": [rng.int(1, 1000) for _ in range(50)]}


def all_thousand(rng):
    # Every number is 1000, the longest encrypted value in range.
    return {"nums": [1000] * 50}


def mixed_extremes(rng):
    # Only the smallest, the largest and the one-thousand values appear.
    return {"nums": [[1, 999, 1000][rng.int(0, 2)] for _ in range(50)]}
