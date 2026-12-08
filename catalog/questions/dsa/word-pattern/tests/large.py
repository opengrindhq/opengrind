"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
PATTERN_LEN = 300
WORD_LEN = 8


def _word(rng):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(WORD_LEN))


def _distinct_words(rng):
    # One distinct word for each of the 26 letters.
    words = []
    while len(words) < 26:
        w = _word(rng)
        if w not in words:
            words.append(w)
    return words


def _pattern(rng):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(PATTERN_LEN))


def matching_pattern(rng):
    pattern = _pattern(rng)
    table = _distinct_words(rng)
    return {"pattern": pattern, "s": " ".join(table[LETTERS.index(c)] for c in pattern)}


def one_wrong_word(rng):
    pattern = _pattern(rng)
    table = _distinct_words(rng)
    words = [table[LETTERS.index(c)] for c in pattern]
    # Swap the last word for the word of a different letter: the pattern no longer matches.
    last = pattern[-1]
    other = next(w for w, c in zip(words, pattern) if c != last)
    words[-1] = other
    return {"pattern": pattern, "s": " ".join(words)}


def random_sentence(rng):
    pattern = _pattern(rng)
    words = [_word(rng) for _ in range(PATTERN_LEN)]
    return {"pattern": pattern, "s": " ".join(words)}
