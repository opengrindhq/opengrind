"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_random(rng):
    # A width between 10^14 and the limit 10^15: a column-by-column count is far too slow here.
    return {"n": rng.int(100_000_000_000_000, 1_000_000_000_000_000)}


def medium_random(rng):
    # A width the column-by-column count can reach, so the answers come from a different place than the limit tests.
    return {"n": rng.int(10_000, 1_000_000)}
