"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LIMIT = 10**9


def random_board(rng):
    return {"board": [[rng.int(-LIMIT, LIMIT) for _ in range(N)] for _ in range(N)]}


def all_negative(rng):
    return {"board": [[-LIMIT] * N for _ in range(N)]}


def heavy_first_column(rng):
    # Column 0 holds the largest values, so every row's best cell sits in the same column.
    board = [[10**8 - i * 1000 - j for j in range(N)] for i in range(N)]
    for i in range(N):
        board[i][0] = LIMIT - i
    return {"board": board}
