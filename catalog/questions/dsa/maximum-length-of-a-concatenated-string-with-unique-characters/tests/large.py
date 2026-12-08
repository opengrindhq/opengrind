"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def alphabet_copies(rng):
    # Sixteen copies of the full alphabet: only one of them can be used, so the answer is 26.
    return {"arr": [ALPHABET] * 16}


def random_words(rng):
    # Sixteen words of 1 to 26 random letters.
    return {"arr": ["".join(ALPHABET[rng.int(0, 25)] for _ in range(rng.int(1, 26))) for _ in range(16)]}


def short_words(rng):
    # Sixteen short words, so many of them can be joined.
    return {"arr": ["".join(ALPHABET[rng.int(0, 25)] for _ in range(rng.int(1, 3))) for _ in range(16)]}
