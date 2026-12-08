"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, 25)] for _ in range(N))}


def one_letter(rng):
    # Every position holds the same letter.
    return {"s": "q" * N}


def alphabet_cycle(rng):
    # The whole alphabet, repeated, so each letter's copies sit far apart.
    return {"s": (LETTERS * 4)[:N]}
