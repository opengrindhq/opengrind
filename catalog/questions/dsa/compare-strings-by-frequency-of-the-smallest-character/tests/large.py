"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COUNT = 2000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, alphabet, low, high):
    length = rng.int(low, high)
    return "".join(alphabet[rng.int(0, len(alphabet) - 1)] for _ in range(length))


def random_words(rng):
    queries = [_word(rng, LETTERS, 1, 10) for _ in range(COUNT)]
    words = [_word(rng, LETTERS, 1, 10) for _ in range(COUNT)]
    return {"queries": queries, "words": words}


def long_words(rng):
    # Every string is at the length limit, so each one has up to 10 copies of its smallest letter.
    queries = [_word(rng, LETTERS, 10, 10) for _ in range(COUNT)]
    words = [_word(rng, LETTERS, 10, 10) for _ in range(COUNT)]
    return {"queries": queries, "words": words}


def two_letter_words(rng):
    # Only a and b, so many words share the same count and the ties matter.
    queries = [_word(rng, "ab", 1, 10) for _ in range(COUNT)]
    words = [_word(rng, "ab", 1, 10) for _ in range(COUNT)]
    return {"queries": queries, "words": words}
