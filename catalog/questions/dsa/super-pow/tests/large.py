"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

DIGITS = 2000
TOTIENT_OF_1337 = 1140


def _random_digits(rng):
    # No leading zero: the first digit is 1 to 9, the rest 0 to 9.
    return [rng.int(1, 9)] + [rng.int(0, 9) for _ in range(DIGITS - 1)]


def random_exponent(rng):
    return {"a": rng.int(1, 2147483647), "b": _random_digits(rng)}


def multiple_of_totient(rng):
    digits = _random_digits(rng)
    value = int("".join(str(d) for d in digits))
    value -= value % TOTIENT_OF_1337
    return {"a": 7, "b": [int(ch) for ch in str(value)]}


def all_nines(rng):
    return {"a": 2147483647, "b": [9] * DIGITS}
