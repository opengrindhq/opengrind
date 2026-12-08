"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = ["qwertyuiop", "asdfghjkl", "zxcvbnm"]
ALL_LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
WORDS = 20
LENGTH = 100


def spell(rng, letters, length):
    # A word of the given length, each letter chosen from the given letters.
    return "".join(letters[rng.int(0, len(letters) - 1)] for _ in range(length))


def one_row_words(rng):
    # Each word sticks to one row, in any case, so every word qualifies.
    words = []
    for _ in range(WORDS):
        row = ROWS[rng.int(0, 2)]
        words.append(spell(rng, row + row.upper(), LENGTH))
    return {"words": words}


def random_words(rng):
    # Letters drawn from the whole alphabet: almost no word stays on one row.
    return {"words": [spell(rng, ALL_LETTERS, LENGTH) for _ in range(WORDS)]}


def top_row_words(rng):
    # Every word is made of top-row letters, in mixed case.
    top = ROWS[0]
    return {"words": [spell(rng, top + top.upper(), LENGTH) for _ in range(WORDS)]}
