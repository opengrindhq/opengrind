"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_value(rng):
    return {"n": rng.int(1, 2147483647)}


def dense_value(rng):
    # Within a thousand of the largest allowed value, so most of the 31 bits are set.
    return {"n": 2147483647 - rng.int(2, 1000)}


def sparse_value(rng):
    # A single 1 bit somewhere in positions 13 to 29.
    return {"n": 1 << rng.int(13, 29)}
