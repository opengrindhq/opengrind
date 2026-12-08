"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def shuffled_alphabet(rng):
    # All 26 letters in a random order: the longest allowed word.
    letters = list(LETTERS)
    rng.shuffle(letters)
    return {"word": "".join(letters)}


def random_subset(rng):
    # A random count between 9 and 25 of distinct letters, in a random order.
    letters = list(LETTERS)
    rng.shuffle(letters)
    return {"word": "".join(letters[:rng.int(9, 25)])}
