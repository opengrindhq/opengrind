"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
VOWELS_HEAVY = "aeiou" + "bcdfghjklmnpqrstvwxyz"


def letters_random_1000(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(1000)), "k": rng.int(1, 1000)}


def vowels_heavy_1000(rng):
    # Vowels are a fifth of the letters here, so equal counts turn up often and k stays at its limit.
    return {"s": "".join(VOWELS_HEAVY[rng.int(0, len(VOWELS_HEAVY) - 1)] for _ in range(1000)), "k": 1000}


def same_letter_1000(rng):
    # One letter repeated: no substring has both kinds, so the answer is zero whatever k is.
    return {"s": LETTERS[rng.int(0, 25)] * 1000, "k": rng.int(1, 1000)}
