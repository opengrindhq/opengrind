"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALL_DIGITS = [str(d) for d in range(1, 10)]


def all_digits_big(rng):
    # Every digit from 1 to 9, and n at its limit: over 400 million numbers to count.
    return {"digits": list(ALL_DIGITS), "n": 10 ** 9}


def random_digits_big(rng):
    # A random choice of five to nine digits, with n between 10^8 and 10^9.
    chosen = sorted(rng.sample(ALL_DIGITS, rng.int(5, 9)))
    return {"digits": chosen, "n": rng.int(10 ** 8, 10 ** 9)}


def high_digits_big(rng):
    # Six large digits and the biggest nine-place n short of the limit.
    return {"digits": ["4", "5", "6", "7", "8", "9"], "n": 999999999}
