"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def whole_sheet(rng):
    # The largest range there is: every column from A to Z and every row from 1 to 9.
    return {"s": "A1:Z9"}


def random_block(rng):
    c1 = rng.int(0, 25)
    c2 = rng.int(c1, 25)
    r1 = rng.int(1, 9)
    r2 = rng.int(r1, 9)
    return {"s": LETTERS[c1] + str(r1) + ":" + LETTERS[c2] + str(r2)}
