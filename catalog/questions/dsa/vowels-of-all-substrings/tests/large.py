"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def max_random(rng):
    return {"word": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def max_vowels(rng):
    # Every letter is a vowel, so the total is as large as the limits allow.
    return {"word": "u" * N}


def max_consonants(rng):
    return {"word": "z" * N}


def overflow_run(rng):
    # 2,500 vowels in a row: the total is 2,607,292,500, past the 32-bit signed limit.
    return {"word": "e" * 2500}
