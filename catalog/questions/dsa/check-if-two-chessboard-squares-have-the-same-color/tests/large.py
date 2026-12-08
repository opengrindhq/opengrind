"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _square(rng):
    return chr(ord("a") + rng.int(0, 7)) + str(rng.int(1, 8))


def random_pair_a(rng):
    return {"coordinate1": _square(rng), "coordinate2": _square(rng)}


def random_pair_b(rng):
    return {"coordinate1": _square(rng), "coordinate2": _square(rng)}
