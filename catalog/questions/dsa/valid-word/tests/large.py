"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS_AND_DIGITS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"
WITH_SYMBOLS = LETTERS_AND_DIGITS + "@#$"


def twenty_valid(rng):
    return {"word": "a" + "9" * 18 + "z"}


def twenty_random(rng):
    return {"word": "".join(LETTERS_AND_DIGITS[rng.int(0, len(LETTERS_AND_DIGITS) - 1)] for _ in range(20))}


def twenty_symbols(rng):
    chars = [WITH_SYMBOLS[rng.int(0, len(WITH_SYMBOLS) - 1)] for _ in range(19)]
    chars.append("#")
    return {"word": "".join(chars)}
