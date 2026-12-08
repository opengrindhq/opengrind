"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def alphabet_fifteen(rng):
    return {"word": "abcdefghijklmno"}


def random_fifteen(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    return {"word": "".join(letters[rng.int(0, 25)] for _ in range(15))}
