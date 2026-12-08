"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def max_length_chain(rng):
    # One word of the longest allowed length, with every one of its prefixes listed in shuffled order.
    word = "".join(LETTERS[rng.int(0, 25)] for _ in range(30))
    words = [word[:k] for k in range(1, 31)]
    rng.shuffle(words)
    return {"words": words}


def tree_words(rng):
    # Each new word extends a word already listed by one letter, so most words can be built.
    words = []
    while len(words) < 1000:
        if words and rng.int(0, 4) > 0:
            base = words[rng.int(0, len(words) - 1)]
            if len(base) < 30:
                words.append(base + LETTERS[rng.int(0, 25)])
        else:
            words.append(LETTERS[rng.int(0, 25)])
    return {"words": words}


def scattered_words(rng):
    # Words of two to thirty letters and no single letter, so no word can be built.
    words = []
    for _ in range(1000):
        length = rng.int(2, 30)
        words.append("".join(LETTERS[rng.int(0, 25)] for _ in range(length)))
    return {"words": words}
