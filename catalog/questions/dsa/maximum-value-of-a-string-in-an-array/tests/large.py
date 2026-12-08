"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz0123456789"
DIGITS = "0123456789"


def all_nines(rng):
    # One hundred strings, each the largest digit-only value a string can hold.
    return {"strs": ["999999999"] * 100}


def random_strings(rng):
    # One hundred strings of random length, mixing letters and digits.
    return {"strs": ["".join(ALPHABET[rng.int(0, 35)] for _ in range(rng.int(1, 9))) for _ in range(100)]}


def random_digits(rng):
    # One hundred nine-digit strings: the numeric rule decides every value.
    return {"strs": ["".join(DIGITS[rng.int(0, 9)] for _ in range(9)) for _ in range(100)]}
