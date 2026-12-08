"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LETTERS = "abcdefghijklmnopqrstuvwxyz"


def random_text(rng):
    s = "".join(LETTERS[rng.int(0, 25)] for _ in range(100))
    return {"s": s, "k": rng.int(0, 2000)}


def all_z_full_budget(rng):
    return {"s": "z" * 100, "k": 2000}


def all_n_partial_budget(rng):
    return {"s": "n" * 100, "k": 1000}
