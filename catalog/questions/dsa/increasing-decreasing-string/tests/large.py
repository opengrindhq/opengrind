"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_letters(rng):
    letters = "abcdefghijklmnopqrstuvwxyz"
    return {"s": "".join(letters[rng.int(0, 25)] for _ in range(500))}


def one_letter(rng):
    # The full 500 characters, all the same letter: the result is just that letter, 500 times.
    return {"s": "z" * 500}


def two_blocks(rng):
    # 250 a's and 250 z's: each round takes one a on the way up and one z on the way down.
    return {"s": "a" * 250 + "z" * 250}
