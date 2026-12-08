"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30


def scrambled_chess(rng):
    # A chessboard with its rows and its columns shuffled, so the answer is a real count of swaps.
    rows = list(range(N))
    cols = list(range(N))
    rng.shuffle(rows)
    rng.shuffle(cols)
    return {"board": [[(rows[i] + cols[j]) % 2 for j in range(N)] for i in range(N)]}


def random_grid(rng):
    return {"board": [[rng.int(0, 1) for _ in range(N)] for _ in range(N)]}


def scrambled_flipped(rng):
    # A shuffled chessboard with one cell flipped: no swaps can repair it.
    board = scrambled_chess(rng)["board"]
    board[rng.int(0, N - 1)][rng.int(0, N - 1)] ^= 1
    return {"board": board}
