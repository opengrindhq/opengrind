"""Generators for the random and large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py)
and returns the arguments by name. Expected outputs are computed by the build, never written here."""


def _cell(n, square):
    # Row 0 is the top row. Square 1 sits at the bottom left and rows alternate direction.
    row, col = divmod(square - 1, n)
    if row % 2 == 1:
        col = n - 1 - col
    return n - 1 - row, col


def mid_random(rng):
    # A 10 by 10 board, where about 30% of the squares start a snake or ladder to any square.
    n = 10
    board = [[-1] * n for _ in range(n)]
    for s in range(2, n * n):
        if rng.int(1, 100) <= 30:
            dest = rng.int(1, n * n)
            if dest != s:
                r, c = _cell(n, s)
                board[r][c] = dest
    return {"board": board}


def big_random(rng):
    # The largest board, with about 20% of the squares starting a snake or ladder to any square.
    n = 20
    board = [[-1] * n for _ in range(n)]
    for s in range(2, n * n):
        if rng.int(1, 100) <= 20:
            dest = rng.int(1, n * n)
            if dest != s:
                r, c = _cell(n, s)
                board[r][c] = dest
    return {"board": board}


def big_ladders(rng):
    # The largest board, mostly ladders that climb forward: the answer stays small.
    n = 20
    board = [[-1] * n for _ in range(n)]
    for s in range(2, n * n):
        if rng.int(1, 100) <= 15:
            dest = rng.int(s + 1, n * n)
            r, c = _cell(n, s)
            board[r][c] = dest
    return {"board": board}


def big_snakes(rng):
    # The largest board, mostly snakes that send you back: many routes are long or lead nowhere.
    n = 20
    board = [[-1] * n for _ in range(n)]
    for s in range(2, n * n):
        if rng.int(1, 100) <= 15:
            dest = rng.int(1, s - 1)
            r, c = _cell(n, s)
            board[r][c] = dest
    return {"board": board}
