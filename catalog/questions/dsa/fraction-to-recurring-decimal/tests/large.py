"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 2147483647


def wide_terminating(rng):
    # A denominator of only twos and fives ends after a few digits, however large the numerator.
    return {"numerator": rng.int(-LIMIT - 1, LIMIT), "denominator": 2 ** rng.int(0, 10) * 5 ** rng.int(0, 8)}


def wide_repeating(rng):
    # A prime-like base under 300 repeats within 300 digits; a power of two in front adds only a few digits.
    base = rng.sample([7, 11, 13, 37, 41, 73, 101, 137, 239, 271], 1)[0]
    return {"numerator": rng.int(-LIMIT - 1, LIMIT), "denominator": base * 2 ** rng.int(0, 10)}


def near_limit(rng):
    # The largest 32-bit magnitudes over a big power of two: the answer ends after at most 30 digits.
    return {"numerator": -rng.int(LIMIT - 1000, LIMIT), "denominator": 2 ** rng.int(20, 30)}


def long_period(rng):
    # 9011 is prime and 10 is a primitive root modulo it, so 1 over 9011 repeats 9010 digits: the longest answers allowed.
    return {"numerator": rng.int(-LIMIT - 1, LIMIT), "denominator": 9011 * 2 ** rng.int(0, 10)}
