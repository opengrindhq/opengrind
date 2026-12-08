"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _letter(rng):
    return chr(rng.int(97, 122))


def _word(rng):
    return "".join(_letter(rng) for _ in range(rng.int(1, 8)))


def fifty_words(rng):
    # Fifty one-letter words make 99 characters: the most words a sentence can hold.
    sentences = [" ".join(_letter(rng) for _ in range(50)) for _ in range(100)]
    return {"sentences": sentences}


def random_sentences(rng):
    sentences = [" ".join(_word(rng) for _ in range(rng.int(1, 10))) for _ in range(100)]
    return {"sentences": sentences}


def long_word(rng):
    # One word of 100 letters, the longest allowed sentence.
    return {"sentences": ["".join(_letter(rng) for _ in range(100))]}
