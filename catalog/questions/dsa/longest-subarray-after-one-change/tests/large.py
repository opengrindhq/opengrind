"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"arr": [rng.int(1, 1_000_000_000) for _ in range(N)]}


def nearly_rising(rng):
    # Strictly rising, except one value copied from its left neighbour: the whole row is fixable.
    arr = [3 * i + 1 for i in range(N)]
    arr[50_000] = arr[49_999]
    return {"arr": arr}


def zigzag(rng):
    # Alternating extremes at the limits.
    return {"arr": [1_000_000_000 if i % 2 else 1 for i in range(N)]}
