"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_pair(rng):
    # Both words at the length limit, drawn from a small alphabet so the letter counts land near each other.
    word1 = "".join("abc"[rng.int(0, 2)] for _ in range(100))
    word2 = "".join("abcd"[rng.int(0, 3)] for _ in range(100))
    return {"word1": word1, "word2": word2}


def random_spread(rng):
    # Both words at the length limit, drawn from all twenty-six letters.
    alphabet = "abcdefghijklmnopqrstuvwxyz"
    word1 = "".join(alphabet[rng.int(0, 25)] for _ in range(100))
    word2 = "".join(alphabet[rng.int(0, 25)] for _ in range(100))
    return {"word1": word1, "word2": word2}


def boundary_pair(rng):
    # Gaps of exactly three for a and for c, none for b, at the length limit.
    return {"word1": "a" * 50 + "b" * 50, "word2": "a" * 47 + "b" * 50 + "c" * 3}
