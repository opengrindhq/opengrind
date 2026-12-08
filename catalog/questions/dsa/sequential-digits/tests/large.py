"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 1_000_000_000


def random_window(rng):
    # A window of random width somewhere in the range.
    low = rng.int(10, 999_000_000)
    high = min(LIMIT, low + rng.int(1_000, 50_000_000))
    return {"low": low, "high": high}


def wide_random(rng):
    # Starts near the bottom and ends near the top: a huge range with a short answer.
    low = rng.int(10, 1_000)
    high = rng.int(900_000_000, LIMIT)
    return {"low": low, "high": high}


def top_band(rng):
    # A band of about a billion numbers that ends exactly at the limit.
    low = rng.int(100_000_000, 999_000_000)
    return {"low": low, "high": LIMIT}
