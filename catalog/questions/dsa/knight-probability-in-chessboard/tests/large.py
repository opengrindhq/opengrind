"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""


def random_board(rng):
    n = 25
    return {"n": n, "k": rng.int(60, 100), "row": rng.int(0, n - 1), "column": rng.int(0, n - 1)}


def centre_long(rng):
    # The middle of the largest board, with the most jumps allowed.
    return {"n": 25, "k": 100, "row": 12, "column": 12}


def corner_random(rng):
    # Near one corner of the largest board, with many jumps.
    return {"n": 25, "k": rng.int(80, 100), "row": 0, "column": rng.int(0, 2)}
