"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

HALF = 15  # n at its limit: the array holds 2 * 15 numbers


def random_thirty(rng):
    return {"nums": [rng.int(-10_000_000, 10_000_000) for _ in range(2 * HALF)]}


def one_big(rng):
    # One huge value among small ones: the best split has to pair it with just the right small values.
    return {"nums": [10_000_000] + [rng.int(-100, 100) for _ in range(2 * HALF - 1)]}


def limit_signs(rng):
    # Every value sits at one of the two limits, in a random order of signs.
    return {"nums": [10_000_000 if rng.int(0, 1) == 0 else -10_000_000 for _ in range(2 * HALF)]}
