# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Rows are capped at 1000 (the limit) and columns at 200, so each grid holds 200,000 cells.

ROWS = 1000
COLS = 200


def random_grid(rng):
    return {'grid': [[rng.int(0, 1) for _ in range(COLS)] for _ in range(ROWS)]}


def checker_grid(rng):
    # Zeros and ones alternate like a chessboard, so many zeros sit next to ones.
    return {'grid': [[(i + j) % 2 for j in range(COLS)] for i in range(ROWS)]}


def sparse_grid(rng):
    # Mostly ones, with a zero about one time in five.
    return {'grid': [[1 if rng.int(1, 5) > 1 else 0 for _ in range(COLS)] for _ in range(ROWS)]}
