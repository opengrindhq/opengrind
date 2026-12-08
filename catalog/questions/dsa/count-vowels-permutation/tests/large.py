"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_length(rng):
    # Long lengths near the limit; 20,000 itself is a fixed test, so the range stops short of it.
    return {"n": rng.int(15000, 19990)}
