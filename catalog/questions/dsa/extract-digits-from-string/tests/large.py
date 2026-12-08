"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000
MIXED = "abcXYZ 0123456789!?,."
DIGITS = "0123456789"
LETTERS = "abcdefghijklmnopqrstuvwxyz "


def large_mixed(rng):
    return {"s": ''.join(MIXED[rng.int(0, len(MIXED) - 1)] for _ in range(N))}


def large_digits(rng):
    return {"s": ''.join(DIGITS[rng.int(0, len(DIGITS) - 1)] for _ in range(N))}


def large_no_digits(rng):
    return {"s": ''.join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(N))}
