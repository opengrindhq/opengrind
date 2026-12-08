"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def wide_quotient(rng):
    # Dividends in the top half of the range over a divisor of 1 or 2.
    return {"dividend": rng.int(2 ** 30, 2 ** 31 - 1), "divisor": rng.int(1, 2)}


def wide_negative(rng):
    # Dividends near the bottom of the range over a small positive divisor.
    return {"dividend": -rng.int(2 ** 30, 2 ** 31), "divisor": rng.int(3, 5)}


def random_pairs(rng):
    divisor = rng.int(1, 2 ** 31 - 1)
    if rng.int(0, 1):
        divisor = -divisor
    return {"dividend": rng.int(-2 ** 31, 2 ** 31 - 1), "divisor": divisor}
