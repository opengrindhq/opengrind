"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50


def small_alphabet(rng):
    # Three candy types: lines form everywhere, and clearing them makes more lines.
    return {"board": [[rng.int(1, 3) for _ in range(N)] for _ in range(N)]}


def wide_alphabet(rng):
    # Candy types from 1 to 2000: almost no line of three forms, so the board stays almost as it is.
    return {"board": [[rng.int(1, 2000) for _ in range(N)] for _ in range(N)]}


def one_value(rng):
    # Every cell holds the largest candy type: the whole board clears in the first round.
    return {"board": [[2000 for _ in range(N)] for _ in range(N)]}
