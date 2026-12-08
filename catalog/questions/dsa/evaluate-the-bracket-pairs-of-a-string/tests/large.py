"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_LENGTH = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def _word(rng, lo, hi):
    return "".join(LETTERS[rng.int(0, 25)] for _ in range(rng.int(lo, hi)))


def _unique_words(rng, count, lo, hi):
    seen = {}
    words = []
    while len(words) < count:
        word = _word(rng, lo, hi)
        if word not in seen:
            seen[word] = True
            words.append(word)
    return words


def random_text(rng):
    # Forty known keys and twenty unknown ones, mixed with plain letters.
    keys = _unique_words(rng, 60, 1, 3)
    parts = []
    length = 0
    while length < MAX_LENGTH - 12:
        if rng.int(0, 2) == 0:
            piece = _word(rng, 1, 2)
        else:
            piece = "(" + keys[rng.int(0, len(keys) - 1)] + ")"
        parts.append(piece)
        length += len(piece)
    knowledge = [[key, _word(rng, 1, 10)] for key in keys[:40]]
    return {"s": "".join(parts), "knowledge": knowledge}


def many_keys(rng):
    # The longest knowledge list allowed, every key a random ten-letter word, and a text that uses them all.
    seen = {}
    knowledge = []
    while len(knowledge) < 100_000:
        key = _word(rng, 10, 10)
        if key not in seen:
            seen[key] = True
            knowledge.append([key, _word(rng, 1, 10)])
    parts = []
    length = 0
    while length < MAX_LENGTH - 12:
        piece = "(" + knowledge[rng.int(0, len(knowledge) - 1)][0] + ")"
        parts.append(piece)
        length += len(piece)
    return {"s": "".join(parts), "knowledge": knowledge}


def repeated_long_key(rng):
    # One ten-letter key repeated until the text is as long as allowed.
    return {"s": "(abcdefghij)" * (MAX_LENGTH // 12), "knowledge": [["abcdefghij", _word(rng, 10, 10)]]}
