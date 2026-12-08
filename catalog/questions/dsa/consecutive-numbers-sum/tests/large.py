"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_big(rng):
    # Near the top of the range, where walking every starting number is far too slow.
    return {"n": rng.int(500_000_000, 1_000_000_000)}


def random_any(rng):
    return {"n": rng.int(1, 1_000_000_000)}
