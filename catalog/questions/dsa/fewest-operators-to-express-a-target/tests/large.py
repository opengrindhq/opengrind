"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

TARGET_LIMIT = 200_000_000


def max_base(rng):
    # The largest base and the largest target.
    return {"x": 100, "target": TARGET_LIMIT}


def random_pair(rng):
    # A random base and a random target anywhere in the range.
    return {"x": rng.int(2, 100), "target": rng.int(1, TARGET_LIMIT)}


def smallest_base(rng):
    # The smallest base and the largest target: the most digits to work through.
    return {"x": 2, "target": TARGET_LIMIT}
