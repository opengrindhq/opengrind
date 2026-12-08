"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def dense_board(rng):
    # Few free cells: most of the board is stones, so long lines of both colors show up.
    board = []
    for _ in range(8):
        row = []
        for _ in range(8):
            roll = rng.int(0, 9)
            row.append("." if roll < 2 else ("W" if roll < 6 else "B"))
        board.append(row)
    r_move = rng.int(0, 7)
    c_move = rng.int(0, 7)
    board[r_move][c_move] = "."
    color = "W" if rng.int(0, 1) == 0 else "B"
    return {"board": board, "r_move": r_move, "c_move": c_move, "color": color}


def sparse_board(rng):
    # Mostly free cells: most lines stop early on a free cell.
    board = []
    for _ in range(8):
        row = []
        for _ in range(8):
            roll = rng.int(0, 9)
            row.append("." if roll < 7 else ("W" if roll < 9 else "B"))
        board.append(row)
    r_move = rng.int(0, 7)
    c_move = rng.int(0, 7)
    board[r_move][c_move] = "."
    color = "W" if rng.int(0, 1) == 0 else "B"
    return {"board": board, "r_move": r_move, "c_move": c_move, "color": color}
