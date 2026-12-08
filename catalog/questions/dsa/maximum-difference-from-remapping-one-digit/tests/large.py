"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_number(rng):
    return {"num": rng.int(10**7, 10**8 - 1)}


def top_range(rng):
    return {"num": rng.int(9 * 10**7, 10**8)}


def zeros_block(rng):
    # Eight digits, starting 1 followed by a run of zeros: many copies of the digit 0 to remap.
    return {"num": 10**7 + rng.int(0, 9999)}
