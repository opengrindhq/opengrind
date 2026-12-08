"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"
N = 2000


def random_letters(rng):
    return {"s": "".join(LETTERS[rng.int(0, len(LETTERS) - 1)] for _ in range(N))}


def one_letter(rng):
    return {"s": "z" * N}


def cycling_letters(rng):
    return {"s": "".join(LETTERS[i % len(LETTERS)] for i in range(N))}
