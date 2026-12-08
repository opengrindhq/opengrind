"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 20_000


def random_pair(rng):
    first = sorted([rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)])
    second = sorted([rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)])
    return {"first": first, "second": second}


def extreme_split(rng):
    # Every value sits at a limit: first holds the largest, second the smallest.
    return {"first": [1_000_000_000] * N, "second": [-1_000_000_000] * N}


def skewed_pair(rng):
    # A long array against a single value from a narrow range, so many values must cross.
    first = sorted([rng.int(-50, 50) for _ in range(N)])
    second = [rng.int(-50, 50)]
    return {"first": first, "second": second}
