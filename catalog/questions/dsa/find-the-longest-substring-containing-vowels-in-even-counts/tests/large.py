"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"
VOWELS = "aeiou"


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def vowels_only(rng):
    return {"s": "".join(VOWELS[rng.int(0, 4)] for _ in range(N))}


def all_consonants(rng):
    return {"s": "b" * N}


def skewed(rng):
    return {"s": "b" * (N - 1) + "a"}
