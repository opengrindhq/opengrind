"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
LENGTH = 12


def _text(rng, letters, length):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(length))


def random_letters(rng):
    return {"s": _text(rng, LETTERS, LENGTH)}


def random_two_letters(rng):
    return {"s": _text(rng, "ab", LENGTH)}


def random_three_letters(rng):
    return {"s": _text(rng, "xyz", LENGTH)}
