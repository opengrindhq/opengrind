"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COUNT = 2000


def _letters(rng, length):
    return "".join(chr(rng.int(97, 122)) for _ in range(length))


def random_words(rng):
    # Lengths from 1 to 7, letters at random: a mix of endings and unrelated words.
    return {"words": [_letters(rng, rng.int(1, 7)) for _ in range(COUNT)]}


def endings_words(rng):
    # Every word is an ending of one 7-letter base word, repeated at random: many repeats and endings.
    base = _letters(rng, 7)
    return {"words": [base[7 - rng.int(1, 7):] for _ in range(COUNT)]}


def full_length_words(rng):
    # Every word uses the full length of 7 letters.
    return {"words": [_letters(rng, 7) for _ in range(COUNT)]}
