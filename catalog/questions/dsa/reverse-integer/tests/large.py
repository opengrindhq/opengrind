"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_int(rng):
    # Any value the constraint allows, drawn evenly, so most inputs use the full width of 32 bits.
    return {"x": rng.int(-2_147_483_648, 2_147_483_647)}
