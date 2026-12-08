"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, length, letters):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(length))


def random_letters(rng):
    return {"text1": _word(rng, 1000, LETTERS), "text2": _word(rng, 1000, LETTERS)}


def random_two_letters(rng):
    return {"text1": _word(rng, 1000, "ab"), "text2": _word(rng, 1000, "ab")}


def random_long_short(rng):
    return {"text1": _word(rng, 1000, LETTERS), "text2": _word(rng, 3, LETTERS)}
