"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ALPHABET = "abcdefghijklmnopqrstuvwxyz"


def random_words(rng):
    letters = list(ALPHABET)
    rng.shuffle(letters)
    allowed = "".join(letters[:20])
    words = []
    for _ in range(10_000):
        length = rng.int(1, 10)
        words.append("".join(ALPHABET[rng.int(0, 25)] for _ in range(length)))
    return {"allowed": allowed, "words": words}


def shuffled_alphabet_words(rng):
    letters = list(ALPHABET)
    rng.shuffle(letters)
    words = ["".join(ALPHABET[rng.int(0, 25)] for _ in range(10)) for _ in range(10_000)]
    return {"allowed": "".join(letters), "words": words}
