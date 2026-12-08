"""Generators for the large tests (see catalog/schema/rng.py). Each takes the seeded rng and returns the
arguments by name. Expected answers are computed by the build, never written here."""

LENGTH = 100
LOWER = "abcdefghijklmnopqrstuvwxyz"
UPPER = LOWER.upper()


def capital_first_word(rng):
    # The longest word the limit allows: one capital at the front, lower case after it.
    rest = "".join(LOWER[rng.int(0, 25)] for _ in range(LENGTH - 1))
    return {"word": UPPER[rng.int(0, 25)] + rest}


def mixed_word(rng):
    # The longest word the limit allows, each letter independently capital or lower case.
    chars = [(UPPER if rng.int(0, 1) else LOWER)[rng.int(0, 25)] for _ in range(LENGTH)]
    return {"word": "".join(chars)}


def upper_word(rng):
    # The longest word the limit allows, every letter a capital.
    return {"word": "".join(UPPER[rng.int(0, 25)] for _ in range(LENGTH))}
