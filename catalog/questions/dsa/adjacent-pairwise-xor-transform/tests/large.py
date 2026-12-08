"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def max_row(rng):
    # Values all sit near the top of the range, so neighbours share their high bits and the XORs are small.
    return {"arr": [rng.int(999_000_000, 1_000_000_000) for _ in range(N)]}


def descending_row(rng):
    return {"arr": [1_000_000_000 - 7 * i for i in range(N)]}
