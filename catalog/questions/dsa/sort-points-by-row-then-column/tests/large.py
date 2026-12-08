"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_points(rng):
    return {"points": [[rng.int(-10_000, 10_000), rng.int(-10_000, 10_000)] for _ in range(N)]}


def reverse_rows(rng):
    # y falls from 10,000 down to 1 while x cycles through -100 to 100.
    return {"points": [[i % 201 - 100, 10_000 - (i * 10_000) // N] for i in range(N)]}


def corners(rng):
    # Every point sits on one of the two extreme corners, so many are duplicates.
    return {"points": [[10_000, 10_000] if i % 2 == 0 else [-10_000, -10_000] for i in range(N)]}
