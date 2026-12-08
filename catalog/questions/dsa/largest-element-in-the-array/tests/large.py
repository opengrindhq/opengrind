"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"arr": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def sorted_row(rng):
    # Rising by 10,000 per step, so the answer is the last element.
    return {"arr": [i * 10_000 - 500_000_000 for i in range(N)]}


def lowest_row(rng):
    # Every value at the lower limit.
    return {"arr": [-1_000_000_000] * N}
