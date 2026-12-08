# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Boards have the maximum 40 rows and no row is already full.

N_ROWS = 40


def random_stack(rng):
    board = []
    for _ in range(N_ROWS):
        row = [rng.int(0, 1) for _ in range(12)]
        if sum(row) == 12:
            row[rng.int(0, 11)] = 0
        board.append(row)
    return {"board": board, "piece": "IOTLJSZ"[rng.int(0, 6)]}


def one_hole_rows(rng):
    # Every row has exactly one empty cell, so many placements can clear rows.
    board = []
    for _ in range(N_ROWS):
        hole = rng.int(0, 11)
        board.append([0 if c == hole else 1 for c in range(12)])
    return {"board": board, "piece": "I"}


def diagonal_holes(rng):
    # Row r always has an empty cell in column r mod 12, so no row is full.
    board = []
    for r in range(N_ROWS):
        row = [rng.int(0, 1) for _ in range(12)]
        row[r % 12] = 0
        board.append(row)
    return {"board": board, "piece": "T"}
