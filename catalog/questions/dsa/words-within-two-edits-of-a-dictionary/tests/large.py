"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
WORDS = 100
LENGTH = 100


def random_words(rng):
    queries = ["".join(LETTERS[rng.int(0, 25)] for _ in range(LENGTH)) for _ in range(WORDS)]
    dictionary = ["".join(LETTERS[rng.int(0, 25)] for _ in range(LENGTH)) for _ in range(WORDS)]
    return {"queries": queries, "dictionary": dictionary}


def near_matches(rng):
    dictionary = ["".join(LETTERS[rng.int(0, 25)] for _ in range(LENGTH)) for _ in range(WORDS)]
    queries = []
    for _ in range(WORDS):
        word = list(dictionary[rng.int(0, WORDS - 1)])
        for _ in range(rng.int(0, 3)):
            word[rng.int(0, LENGTH - 1)] = LETTERS[rng.int(0, 25)]
        queries.append("".join(word))
    return {"queries": queries, "dictionary": dictionary}
