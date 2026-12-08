"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def mid_bottles(rng):
    return {"num_bottles": rng.int(60, 99), "num_exchange": rng.int(30, 99)}


def cheap_hundred(rng):
    # Full stock and a cheap first trade: the price climbs slowly, so many trades happen.
    return {"num_bottles": 100, "num_exchange": rng.int(2, 9)}


def cheap_mid(rng):
    return {"num_bottles": rng.int(60, 99), "num_exchange": rng.int(2, 9)}
