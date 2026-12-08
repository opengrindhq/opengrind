"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

CELLS = 10_000


def row_max(rng):
    return {"mat": [[rng.int(-100_000, 100_000) for _ in range(CELLS)]]}


def column_max(rng):
    return {"mat": [[rng.int(-100_000, 100_000)] for _ in range(CELLS)]}


def square_max(rng):
    return {"mat": [[rng.int(-100_000, 100_000) for _ in range(100)] for _ in range(100)]}
