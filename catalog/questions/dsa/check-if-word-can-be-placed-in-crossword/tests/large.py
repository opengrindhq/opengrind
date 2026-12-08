"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 400
COLS = 500  # 400 * 500 = 200,000 cells, the limit
LETTERS = "abcd"


def random_board(rng):
    board = []
    for _ in range(ROWS):
        row = []
        for _ in range(COLS):
            roll = rng.int(0, 99)
            if roll < 35:
                row.append("#")
            elif roll < 70:
                row.append(" ")
            else:
                row.append(LETTERS[rng.int(0, 3)])
        board.append(row)
    word = "".join(LETTERS[rng.int(0, 3)] for _ in range(6))
    return {"board": board, "word": word}


def open_board(rng):
    # Every cell open, and a word as long as a row: it fits at once in the first row.
    board = [[" "] * COLS for _ in range(ROWS)]
    return {"board": board, "word": "a" * COLS}


def checkerboard(rng):
    # Blocked and open cells alternate, so no open stretch is longer than one cell; the word is as long as a row.
    board = [["#" if (i + j) % 2 == 0 else " " for j in range(COLS)] for i in range(ROWS)]
    return {"board": board, "word": "a" * COLS}
