"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    # A full 3 by 3 grid of random bits: the largest size the statement allows.
    return {"mat": [[rng.int(0, 1) for _ in range(3)] for _ in range(3)]}


def sparse_grid(rng):
    # About one cell in four is a 1, so the presses have to reach across the whole grid.
    return {"mat": [[1 if rng.int(0, 3) == 0 else 0 for _ in range(3)] for _ in range(3)]}
