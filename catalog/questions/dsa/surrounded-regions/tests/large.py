"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200


def max_snake(rng):
    # A single O path that snakes through the interior, walled in by X. Walking it is deep.
    board = []
    for r in range(N):
        row = ["X"] * N
        if 0 < r < N - 1:
            if r % 2 == 0:
                for c in range(1, N - 1):
                    row[c] = "O"
            else:
                row[N - 2 if ((r - 1) // 2) % 2 == 0 else 1] = "O"
        board.append(row)
    return {"board": board}


def max_random(rng):
    return {"board": [["O" if rng.int(0, 99) < 55 else "X" for _ in range(N)] for _ in range(N)]}


def max_blocks(rng):
    # Mostly X, with small scattered O cells: many separate regions, most of them enclosed.
    return {"board": [["O" if rng.int(0, 99) < 4 else "X" for _ in range(N)] for _ in range(N)]}


def max_all_o(rng):
    # Every cell is O, so every region touches the edge.
    return {"board": [["O"] * N for _ in range(N)]}


def max_open_snake(rng):
    # The same snake, but its far end reaches the right edge. Each search walks most of it before escaping.
    board = max_snake(rng)["board"]
    board[N - 2][N - 1] = "O"
    return {"board": board}
