"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 200


def checkerboard_200(rng):
    # Ships of one cell, spaced so that no two touch: the largest possible count on this board.
    return {"board": [["X" if r % 2 == 0 and c % 2 == 0 else "." for c in range(M)] for r in range(M)]}


def place_ships(rng, m, n, tries):
    # Drop random straight ships of 1 to 5 cells, keeping every new ship clear of the ones already placed.
    board = [["."] * n for _ in range(m)]
    for _ in range(tries):
        r = rng.int(0, m - 1)
        c = rng.int(0, n - 1)
        length = rng.int(1, 5)
        down = rng.int(0, 1) == 1
        cells = [(r + t, c) if down else (r, c + t) for t in range(length)]
        if any(y >= m or x >= n for y, x in cells):
            continue
        clear = True
        for y, x in cells:
            for dy, dx in ((0, 0), (-1, 0), (1, 0), (0, -1), (0, 1)):
                yy, xx = y + dy, x + dx
                if 0 <= yy < m and 0 <= xx < n and board[yy][xx] == "X":
                    clear = False
        if clear:
            for y, x in cells:
                board[y][x] = "X"
    return board


def random_ships_200(rng):
    return {"board": place_ships(rng, M, M, 4000)}


def row_strip_200(rng):
    return {"board": place_ships(rng, 1, M, 400)}


def empty_200(rng):
    return {"board": [["."] * M for _ in range(M)]}
