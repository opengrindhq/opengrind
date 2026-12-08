"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Boards are at the constraint limit: 25 rows of 25 cells."""

ROWS = 25
COLS = 25


def random_board(rng):
    return {"board": [[rng.int(0, 1) for _ in range(COLS)] for _ in range(ROWS)]}


def all_live(rng):
    # Every interior cell has eight live neighbours, so almost every cell dies at once.
    return {"board": [[1] * COLS for _ in range(ROWS)]}


def checkerboard(rng):
    # Every inner cell has four live neighbours, so inner live cells die and inner dead cells stay dead;
    # the border follows the edge counts.
    return {"board": [[(r + c) % 2 for c in range(COLS)] for r in range(ROWS)]}
