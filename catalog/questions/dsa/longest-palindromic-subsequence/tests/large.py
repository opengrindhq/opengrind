"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def random_binary(rng):
    # Two letters only, so many long palindromes hide in the string.
    return {"s": "".join("ab"[rng.int(0, 1)] for _ in range(1000))}


def random_letters(rng):
    return {"s": "".join(ALPHABET[rng.int(0, 25)] for _ in range(1000))}


def repeated_block(rng):
    # The block abc repeated to the length limit: the answer is far from the length of the string.
    return {"s": ("abc" * 334)[:1000]}
