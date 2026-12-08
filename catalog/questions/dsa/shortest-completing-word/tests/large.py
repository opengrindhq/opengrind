"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
SIXTEEN = "abcdefghijklmnop"


def random_words(rng):
    # 1000 random words of 1 to 15 letters. The plate needs two e's, which many words have.
    words = []
    for _ in range(1000):
        length = rng.int(1, 15)
        words.append("".join(LETTERS[rng.int(0, 25)] for _ in range(length)))
    return {"license_plate": "e e", "words": words}


def tight_words(rng):
    # 999 random words of 15 letters from a-p, then the one word that holds a to g, shuffled in.
    words = []
    for _ in range(999):
        words.append("".join(SIXTEEN[rng.int(0, 15)] for _ in range(15)))
    words.append("abcdefg" + "h" * 8)
    rng.shuffle(words)
    return {"license_plate": "abcdefg", "words": words}
