"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"
MAX_LEN = 100


def random_word(rng):
    return {"target": "".join(LETTERS[rng.int(0, 25)] for _ in range(MAX_LEN))}


def all_z_word(rng):
    return {"target": "z" * MAX_LEN}


def zigzag_word(rng):
    return {"target": "za" * (MAX_LEN // 2)}
