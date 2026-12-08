"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 1000
COLS = 1000


def random_grid(rng):
    # Every cell is a fresh random value, and k is random too, so ties are rare.
    matrix = [[rng.int(0, 1_000_000) for _ in range(COLS)] for _ in range(ROWS)]
    return {"matrix": matrix, "k": rng.int(1, ROWS * COLS)}


def full_grid(rng):
    # Every cell at the top limit. Rectangles with an odd number of cells keep the value, the rest cancel to zero.
    matrix = [[1_000_000] * COLS for _ in range(ROWS)]
    return {"matrix": matrix, "k": rng.int(1, ROWS * COLS)}
