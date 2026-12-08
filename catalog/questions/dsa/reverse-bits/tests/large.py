"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_word(rng):
    return {"n": rng.int(0, 4_294_967_295)}


def single_bit(rng):
    return {"n": 1 << rng.int(0, 31)}
