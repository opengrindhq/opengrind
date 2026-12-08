"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 50


def random_board(rng):
    # About one cell in five is a mine; the click lands on a random cell.
    board = [["M" if rng.int(0, 4) == 0 else "E" for _ in range(SIZE)] for _ in range(SIZE)]
    return {"board": board, "click": [rng.int(0, SIZE - 1), rng.int(0, SIZE - 1)]}


def open_field(rng):
    # One mine in the far corner: a click on the opposite corner opens almost the whole board.
    board = [["E"] * SIZE for _ in range(SIZE)]
    board[SIZE - 1][SIZE - 1] = "M"
    return {"board": board, "click": [0, 0]}
