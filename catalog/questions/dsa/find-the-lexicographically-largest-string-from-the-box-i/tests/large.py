"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_word(rng):
    return {"word": "".join(LETTERS[rng.int(0, 25)] for _ in range(5000)), "num_friends": 2000}


def periodic_word(rng):
    # The alphabet in reverse, repeated: the largest pieces start with z.
    pattern = "zyxwvutsrqponmlkjihgfedcba"
    return {"word": "".join(pattern[i % 26] for i in range(5000)), "num_friends": 7}


def all_a_word(rng):
    return {"word": "a" * 5000, "num_friends": 2500}
