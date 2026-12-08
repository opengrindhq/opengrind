"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def big_bottles(rng):
    return {"num_bottles": 100, "num_exchange": rng.int(3, 99)}


def big_exchange(rng):
    return {"num_bottles": rng.int(50, 99), "num_exchange": 100}
