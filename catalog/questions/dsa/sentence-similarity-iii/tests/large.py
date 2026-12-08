"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"


def _word(rng):
    return "".join(LETTERS[rng.int(0, 51)] for _ in range(rng.int(1, 8)))


def _words(rng, limit):
    # Random words, added while the sentence they make, with single spaces, stays within limit characters.
    words, length = [], 0
    while True:
        word = _word(rng)
        extra = len(word) + (1 if words else 0)
        if length + extra > limit:
            return words
        words.append(word)
        length += extra


def long_insert(rng):
    # A sentence, and the same sentence with one run of words inserted: similar.
    base = _words(rng, 50)
    cut = rng.int(0, len(base))
    block = _words(rng, 45)
    longer = base[:cut] + block + base[cut:]
    return {"sentence1": " ".join(base), "sentence2": " ".join(longer)}


def long_mismatch(rng):
    # Two unrelated sentences at the length limit: not similar.
    return {"sentence1": " ".join(_words(rng, 100)), "sentence2": " ".join(_words(rng, 100))}


def long_same_ends(rng):
    # Both sentences share a start and an end; the longer one has a run of words in the middle.
    head = _words(rng, 40)
    tail = _words(rng, 40)
    middle = _words(rng, 15)
    return {"sentence1": " ".join(head + tail), "sentence2": " ".join(head + middle + tail)}
