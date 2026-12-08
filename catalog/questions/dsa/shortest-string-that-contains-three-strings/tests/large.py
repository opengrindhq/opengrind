"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
LENGTH = 100


def _text(rng, letters, length):
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(length))


def random_binary(rng):
    return {"a": _text(rng, "ab", LENGTH), "b": _text(rng, "ab", LENGTH), "c": _text(rng, "ab", LENGTH)}


def random_letters(rng):
    return {"a": _text(rng, LETTERS, LENGTH), "b": _text(rng, LETTERS, LENGTH), "c": _text(rng, LETTERS, LENGTH)}


def cut_from_one(rng):
    # Three pieces of one string, overlapping, so the best answer shares most of its letters.
    whole = _text(rng, "abc", LENGTH)
    return {"a": whole[10:40], "b": whole[30:70], "c": whole[60:100]}
