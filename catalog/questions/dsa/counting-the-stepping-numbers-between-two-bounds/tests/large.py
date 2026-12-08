"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

DIGITS = 100


def random_bounds(rng):
    first = str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(DIGITS - 1))
    second = str(rng.int(1, 9)) + "".join(str(rng.int(0, 9)) for _ in range(DIGITS - 1))
    low, high = (first, second) if first <= second else (second, first)
    return {"low": low, "high": high}


def full_range(rng):
    # Every number from 1 up to the largest 100-digit number.
    return {"low": "1", "high": "9" * DIGITS}


def small_digit_bounds(rng):
    # Digits 0 to 2 only: zeros and ones dominate, so many long numbers break the rule.
    first = "1" + "".join(str(rng.int(0, 2)) for _ in range(DIGITS - 1))
    second = "1" + "".join(str(rng.int(0, 2)) for _ in range(DIGITS - 1))
    low, high = (first, second) if first <= second else (second, first)
    return {"low": low, "high": high}
