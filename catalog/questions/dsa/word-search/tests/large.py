"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def random_letters(rng):
    board = [[LETTERS[rng.int(0, 25)] for _ in range(6)] for _ in range(6)]
    word = "".join(LETTERS[rng.int(0, 25)] for _ in range(15))
    return {"board": board, "word": word}


def no_b_start(rng):
    return {"board": [["A"] * 6 for _ in range(6)], "word": "B" + "A" * 14}


def all_a_fits(rng):
    return {"board": [["A"] * 6 for _ in range(6)], "word": "A" * 15}
