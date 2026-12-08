"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_big(rng):
    # A random n in the top half of the allowed range, so no shortcut for small values helps.
    return {"n": rng.int(500_000_000, 1_000_000_000)}
