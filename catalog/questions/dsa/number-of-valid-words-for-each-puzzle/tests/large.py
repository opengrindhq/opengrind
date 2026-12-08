"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

WORD_LETTERS = "abcdefgh"
PUZZLE_LETTERS = "abcdefghij"


def _word(rng, lo, hi):
    length = rng.int(lo, hi)
    return "".join(WORD_LETTERS[rng.int(0, len(WORD_LETTERS) - 1)] for _ in range(length))


def _puzzle(rng):
    return "".join(rng.sample(PUZZLE_LETTERS, 7))


def many_words(rng):
    words = [_word(rng, 4, 12) for _ in range(100_000)]
    puzzles = [_puzzle(rng) for _ in range(10_000)]
    return {"words": words, "puzzles": puzzles}


def long_words(rng):
    words = [_word(rng, 4, 50) for _ in range(1_000)]
    puzzles = [_puzzle(rng) for _ in range(10_000)]
    return {"words": words, "puzzles": puzzles}


def repeated_words(rng):
    # Five different words, each copy counted: the same few words repeated many times.
    pool = [_word(rng, 4, 8) for _ in range(5)]
    words = [pool[rng.int(0, 4)] for _ in range(100_000)]
    puzzles = [_puzzle(rng) for _ in range(10_000)]
    return {"words": words, "puzzles": puzzles}
