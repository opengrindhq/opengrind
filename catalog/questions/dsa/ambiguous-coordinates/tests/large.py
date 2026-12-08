"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

DIGITS = 10  # the longest allowed string is 12 characters: two brackets and ten digits


def random_digits(rng):
    return {"s": "(" + "".join(str(rng.int(0, 9)) for _ in range(DIGITS)) + ")"}


def many_zeros(rng):
    # About one digit in four is zero, so many splits hit a zero that cannot stand alone.
    digits = ["0" if rng.int(0, 3) == 0 else str(rng.int(1, 9)) for _ in range(DIGITS)]
    return {"s": "(" + "".join(digits) + ")"}


def all_ones(rng):
    return {"s": "(" + "1" * DIGITS + ")"}
