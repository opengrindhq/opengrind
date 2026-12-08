"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
LIMIT = 500


def _words(rng):
    # Random words of 1 to 9 letters, with one space between words, kept within the 500-character limit.
    words = []
    total = 0
    while True:
        size = rng.int(1, 9)
        cost = size if not words else size + 1
        if total + cost > LIMIT:
            return words
        words.append("".join(LETTERS[rng.int(0, 51)] for _ in range(size)))
        total += cost


def long_line(rng):
    words = _words(rng)
    return {"s": " ".join(words), "k": rng.int(1, len(words))}


def long_line_all(rng):
    # k equals the word count: the whole long line is kept.
    words = _words(rng)
    return {"s": " ".join(words), "k": len(words)}


def long_line_one(rng):
    words = _words(rng)
    return {"s": " ".join(words), "k": 1}
