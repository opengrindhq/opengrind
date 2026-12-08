# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
CONSONANTS = "bcdfghjklmnpqrstvwxyz"


def random_word(rng):
    return {"word": "".join(LETTERS[rng.int(0, 51)] for _ in range(50))}


def all_consonants(rng):
    return {"word": "".join(CONSONANTS[rng.int(0, 20)] for _ in range(50))}


def padded_word(rng):
    # Spaces and a question mark around 44 mixed-case letters: the punctuation must stay put.
    letters = "".join(LETTERS[rng.int(0, 51)] for _ in range(44))
    return {"word": "  " + letters + "?"}
