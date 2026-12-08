"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]}


def all_even_row(rng):
    # Every value is even, from the far negative end to the far positive end.
    return {"nums": [2 * rng.int(-500_000_000, 500_000_000) for _ in range(N)]}


def all_odd_row(rng):
    # Every value is odd, so the answer is 0.
    return {"nums": [2 * rng.int(-500_000_000, 499_999_999) + 1 for _ in range(N)]}
