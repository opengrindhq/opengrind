"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, alphabet, length):
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(length))


def random_letters(rng):
    return {"arr": [_word(rng, LETTERS, 20) for _ in range(N)]}


def two_letters(rng):
    return {"arr": [_word(rng, "ab", 20) for _ in range(N)]}


def mixed_lengths(rng):
    return {"arr": [_word(rng, "abcd", rng.int(1, 20)) for _ in range(N)]}
