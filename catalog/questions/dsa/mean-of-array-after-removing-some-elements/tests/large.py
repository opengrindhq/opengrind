"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 100_000


def random_typical(rng):
    # A length that is a multiple of 20, with values spread over the whole range.
    n = 20 * rng.int(1, 50)
    return {"arr": [rng.int(0, LIMIT) for _ in range(n)]}


def max_random(rng):
    # The longest allowed array, with values spread over the whole range.
    return {"arr": [rng.int(0, LIMIT) for _ in range(1000)]}


def extremes(rng):
    # The longest allowed array, with only the two end values, so the trimmed ends are full of copies.
    return {"arr": [rng.int(0, 1) * LIMIT for _ in range(1000)]}
