"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
WORD_LENGTH = 20


def _word(rng):
    return "".join(LETTERS[rng.int(0, 51)] for _ in range(WORD_LENGTH))


def shuffled_long(rng):
    # Nine 20-letter words with the digits 1 to 9 in a random order: 197 characters in all.
    words = [_word(rng) + str(i) for i in range(1, 10)]
    rng.shuffle(words)
    return {"s": " ".join(words)}


def reversed_long(rng):
    # The same size, but the digits run from 9 down to 1, so every word is out of place.
    words = [_word(rng) + str(i) for i in range(9, 0, -1)]
    return {"s": " ".join(words)}
