"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 2_147_483_647


def random_small(rng):
    # A pile of a few thousand stones at most.
    return {"n": rng.int(3, 3000)}


def random_large(rng):
    # Any pile up to the limit.
    return {"n": rng.int(1, LIMIT)}


def multiple_large(rng):
    # A multiple of four near the top of the range.
    return {"n": 4 * rng.int(400_000_000, 536_870_911)}
