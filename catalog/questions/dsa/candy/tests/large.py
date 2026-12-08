"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 20_000


def random_row(rng):
    # Ratings anywhere in the allowed range, for a full-length row.
    return {"ratings": [rng.int(0, 20_000) for _ in range(N)]}


def falling_row(rng):
    # Every rating lower than the one before it: one long falling run, the worst case for a left-to-right pass alone.
    return {"ratings": [20_000 - i for i in range(N)]}


def small_range_row(rng):
    # Only a few rating values, so there are many ties and short runs.
    return {"ratings": [rng.int(0, 3) for _ in range(N)]}
