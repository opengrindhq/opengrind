"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_ab(rng):
    # Fifty words of one to ten letters, each letter a or b: many words start or end others.
    words = []
    for _ in range(50):
        length = rng.int(1, 10)
        words.append("".join("ab"[rng.int(0, 1)] for _ in range(length)))
    return {"words": words}


def all_q_max(rng):
    # Fifty words made of one letter, lengths cycling from 1 to 10: the longest words are ten letters.
    return {"words": ["q" * (1 + i % 10) for i in range(50)]}


def random_mid(rng):
    # Twenty words of one to six letters from a small alphabet.
    letters = "abcxyz"
    words = []
    for _ in range(20):
        length = rng.int(1, 6)
        words.append("".join(letters[rng.int(0, 5)] for _ in range(length)))
    return {"words": words}
