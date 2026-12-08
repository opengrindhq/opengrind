"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # Both numbers near the top of the range, where the most candidates have to be checked.
    return {"a": rng.int(900, 1000), "b": rng.int(900, 1000)}
