"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOW = -2147483648
HIGH = 2147483647


def random_value(rng):
    return {"n": rng.int(LOW, HIGH)}


def random_power(rng):
    # A power of three inside the 32-bit range, so the answer is always true.
    return {"n": 3 ** rng.int(7, 18)}

