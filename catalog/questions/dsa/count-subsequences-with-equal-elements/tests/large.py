"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def full_equal(rng):
    # Every value equal: the count is 2 to the power N, minus 1, taken modulo 10^9 + 7.
    return {"arr": [7] * N}


def random_values(rng):
    # Values from a small range, so each value repeats about 100 times.
    return {"arr": [rng.int(0, 999) for _ in range(N)]}


def few_values(rng):
    # Only three distinct values, at both ends of the range and in the middle.
    return {"arr": [[0, 1, 1_000_000_000][rng.int(0, 2)] for _ in range(N)]}


def wide_values(rng):
    # Values spread across the whole range, mostly distinct.
    return {"arr": [rng.int(0, 1_000_000_000) for _ in range(N)]}
