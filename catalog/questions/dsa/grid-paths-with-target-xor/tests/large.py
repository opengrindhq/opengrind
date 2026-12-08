"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def zeros_40(rng):
    return {"grid": [[0] * 40 for _ in range(40)], "k": 0}


def random_grid(rng):
    return {"grid": [[rng.int(0, 15) for _ in range(300)] for _ in range(300)], "k": rng.int(0, 15)}


def zeros_300(rng):
    return {"grid": [[0] * 300 for _ in range(300)], "k": 0}
