"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 1_000_000


def random_window(rng):
    # A window about a hundred thousand wide, somewhere near the top of the range.
    left = rng.int(2, 900_000)
    right = min(LIMIT, left + rng.int(1_000, 100_000))
    return {"left": left, "right": right}


def wide_from_small(rng):
    # Starts near the bottom and runs to the limit: almost a million numbers.
    return {"left": rng.int(2, 1_000), "right": LIMIT}


def random_span(rng):
    left = rng.int(1, 500_000)
    right = rng.int(left, LIMIT)
    return {"left": left, "right": right}
