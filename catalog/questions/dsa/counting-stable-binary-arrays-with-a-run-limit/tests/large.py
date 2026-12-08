"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_parameters(rng):
    return {"zero": rng.int(500, 1000), "one": rng.int(500, 1000), "limit": rng.int(1, 60)}


def largest_input(rng):
    return {"zero": 1000, "one": 1000, "limit": 1000}
