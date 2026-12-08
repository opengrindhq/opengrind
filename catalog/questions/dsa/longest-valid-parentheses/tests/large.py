"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_short(rng):
    return {"s": "".join("()"[rng.int(0, 1)] for _ in range(40))}


def random_long(rng):
    return {"s": "".join("()"[rng.int(0, 1)] for _ in range(30000))}


def nested_block(rng):
    return {"s": "(" * 15000 + ")" * 15000}
