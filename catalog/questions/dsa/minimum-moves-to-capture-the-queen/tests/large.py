"""Generators for the large tests. The board has only 64 squares, so the large tests place the three pieces
on the whole board, or on its outer ring, using the harness's seeded rng."""

SQUARES = [(row, col) for row in range(1, 9) for col in range(1, 9)]
EDGE = [(row, col) for row, col in SQUARES if row in (1, 8) or col in (1, 8)]


def random_board(rng):
    # Three different squares anywhere on the board: rook, bishop, then queen.
    rook, bishop, queen = rng.sample(SQUARES, 3)
    return {"a": rook[0], "b": rook[1], "c": bishop[0], "d": bishop[1], "e": queen[0], "f": queen[1]}


def edge_board(rng):
    # Three different squares on the outer ring, where the lines are longest and the corners are close.
    rook, bishop, queen = rng.sample(EDGE, 3)
    return {"a": rook[0], "b": rook[1], "c": bishop[0], "d": bishop[1], "e": queen[0], "f": queen[1]}
