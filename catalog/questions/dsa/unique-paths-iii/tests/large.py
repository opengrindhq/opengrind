"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _grid(rng, rows, cols):
    # One start and one finish at random cells, of opposite colours on a chessboard pattern so a walk can exist.
    # About one cell in eight is blocked; the rest are empty.
    cells = rows * cols
    while True:
        start, finish = rng.sample(range(cells), 2)
        if (start // cols + start % cols + finish // cols + finish % cols) % 2 == 1:
            break
    grid = [[-1 if rng.int(0, 7) == 0 else 0 for _ in range(cols)] for _ in range(rows)]
    grid[start // cols][start % cols] = 1
    grid[finish // cols][finish % cols] = 2
    return grid


def random_small(rng):
    return {"grid": _grid(rng, rng.int(2, 4), rng.int(2, 5))}


def random_large(rng):
    # Full size: 20 cells, as a 4 x 5 or 5 x 4 grid.
    if rng.int(0, 1):
        return {"grid": _grid(rng, 4, 5)}
    return {"grid": _grid(rng, 5, 4)}
