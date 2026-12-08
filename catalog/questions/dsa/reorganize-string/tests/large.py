"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def two_letters(rng):
    letters = ["a"] * 250 + ["b"] * 250
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def dominant_letter(rng):
    others = [["a", "b", "c", "d", "e"][rng.int(0, 4)] for _ in range(250)]
    letters = ["z"] * 250 + others
    rng.shuffle(letters)
    return {"s": "".join(letters)}


def too_many(rng):
    others = [["a", "b", "c", "d", "e"][rng.int(0, 4)] for _ in range(249)]
    letters = ["q"] * 251 + others
    rng.shuffle(letters)
    return {"s": "".join(letters)}
