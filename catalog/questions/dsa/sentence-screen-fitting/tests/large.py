"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 20_000
COLS = 20_000
WORDS = 100


def random_words(rng):
    # Mixed lengths from 1 to 10, so no two lines break the same way.
    sentence = []
    for _ in range(WORDS):
        length = rng.int(1, 10)
        word = ""
        for _ in range(length):
            word += chr(rng.int(97, 122))
        sentence.append(word)
    return {"sentence": sentence, "rows": ROWS, "cols": COLS}


def one_letter_words(rng):
    # Every word is one letter, so a single line holds about ten thousand words.
    sentence = []
    for _ in range(WORDS):
        sentence.append(chr(rng.int(97, 122)))
    return {"sentence": sentence, "rows": ROWS, "cols": COLS}


def long_words(rng):
    # Every word is ten letters, the longest allowed, so each line holds about eighteen hundred words.
    sentence = []
    for _ in range(WORDS):
        word = ""
        for _ in range(10):
            word += chr(rng.int(97, 122))
        sentence.append(word)
    return {"sentence": sentence, "rows": ROWS, "cols": COLS}
