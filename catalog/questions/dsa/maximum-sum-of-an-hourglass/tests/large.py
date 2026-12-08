"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    return {"grid": [[rng.int(0, 1000000) for _ in range(150)] for _ in range(150)]}


def full_grid(rng):
    # Every cell at the limit: the largest possible total, 7 times 10^6.
    return {"grid": [[1000000] * 150 for _ in range(150)]}


def narrow_grid(rng):
    # Three rows: only one hourglass row band exists, so the answer is the best of 148 positions across.
    # Cells are drawn from a small range, so many positions tie.
    return {"grid": [[rng.int(0, 3) for _ in range(150)] for _ in range(3)]}
