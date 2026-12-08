"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_letters(rng):
    return {"s": "".join([LETTERS[rng.int(0, 25)] for _ in range(N)]), "t": 100_000}


def all_zs(rng):
    return {"s": "z" * N, "t": 100_000}


def all_as(rng):
    # Every a reaches z after 25 steps and keeps splitting after that.
    return {"s": "a" * N, "t": 99_999}
