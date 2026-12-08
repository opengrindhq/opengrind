"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

BASE = [[(3 * (r % 3) + r // 3 + c) % 9 + 1 for c in range(9)] for r in range(9)]


def _valid_board(rng):
    # The base pattern with its digits renamed at random: still a complete valid board.
    digits = list(range(1, 10))
    rng.shuffle(digits)
    return [[digits[v - 1] for v in row] for row in BASE]


def _text(board):
    return [[str(v) for v in row] for row in board]


def random_valid_full(rng):
    return {"board": _text(_valid_board(rng))}


def random_valid_partial(rng):
    # About 60% of the cells are emptied; what is left still follows the rules.
    board = _valid_board(rng)
    return {"board": [["." if rng.int(0, 9) < 6 else str(v) for v in row] for row in board]}


def random_invalid_full(rng):
    # A complete board with one cell copying a digit from elsewhere in its row, so the row repeats.
    board = _valid_board(rng)
    r = rng.int(0, 8)
    c = rng.int(0, 8)
    other = (c + rng.int(1, 8)) % 9
    board[r][c] = board[r][other]
    return {"board": _text(board)}
