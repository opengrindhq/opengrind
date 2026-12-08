"""Generators for the random boards. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here. The board is always
eight by eight with exactly one rook, the largest size the statement allows."""


def random_board(rng):
    rook = rng.int(0, 63)
    cells = []
    for i in range(64):
        if i == rook:
            cells.append("R")
        else:
            roll = rng.int(0, 99)
            cells.append("p" if roll < 25 else "B" if roll < 35 else ".")
    return {"board": [cells[r * 8:(r + 1) * 8] for r in range(8)]}


def sparse_board(rng):
    rook = rng.int(0, 63)
    cells = []
    for i in range(64):
        if i == rook:
            cells.append("R")
        else:
            roll = rng.int(0, 99)
            cells.append("p" if roll < 5 else "B" if roll < 8 else ".")
    return {"board": [cells[r * 8:(r + 1) * 8] for r in range(8)]}


def pawn_heavy(rng):
    rook = rng.int(0, 63)
    cells = []
    for i in range(64):
        if i == rook:
            cells.append("R")
        else:
            roll = rng.int(0, 99)
            cells.append("p" if roll < 45 else "B" if roll < 50 else ".")
    return {"board": [cells[r * 8:(r + 1) * 8] for r in range(8)]}


def bishop_heavy(rng):
    rook = rng.int(0, 63)
    cells = []
    for i in range(64):
        if i == rook:
            cells.append("R")
        else:
            roll = rng.int(0, 99)
            cells.append("p" if roll < 15 else "B" if roll < 65 else ".")
    return {"board": [cells[r * 8:(r + 1) * 8] for r in range(8)]}
