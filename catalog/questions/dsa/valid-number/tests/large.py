"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

DIGITS = "0123456789"
NOISE = "0123456789e.+-"
LENGTH = 20


def _digits(rng, n):
    return "".join(DIGITS[rng.int(0, 9)] for _ in range(n))


def long_decimal(rng):
    # A sign, nine digits, a dot and nine more digits: the longest decimal the limit allows.
    return {"s": "-" + _digits(rng, 9) + "." + _digits(rng, 9)}


def long_exponent(rng):
    # A long mantissa, then an exponent with its own sign.
    return {"s": "+" + _digits(rng, 12) + "e-" + _digits(rng, 5)}


def noise(rng):
    # Characters drawn from the number alphabet at random: mostly not numbers, but some are.
    return {"s": "".join(NOISE[rng.int(0, len(NOISE) - 1)] for _ in range(LENGTH))}
