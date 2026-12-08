"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    # 100 rows of 1000 random values: most cells have a few bigger neighbours, so the walks branch a lot.
    return {"grid": [[rng.int(1, 10**6) for _ in range(1000)] for _ in range(100)]}


def ramp_grid(rng):
    # Every column is bigger than the one before, so every step is allowed and a walk can cross the whole grid.
    return {"grid": [[c * 1000 + r + 1 for c in range(1000)] for r in range(100)]}


def flat_grid(rng):
    # Every value is at the top of the range: no step is ever strictly bigger, so the answer is zero.
    return {"grid": [[10**6] * 100 for _ in range(1000)]}
