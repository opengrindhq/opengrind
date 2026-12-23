import itertools


def solve_n_queens(n: int) -> list[list[str]]:
    boards = []
    for columns in itertools.product(range(n), repeat=n):  # columns[row] is that row's queen
        if len(set(columns)) < n:
            continue
        board = ["." * c + "Q" + "." * (n - c - 1) for c in columns]
        # The pairs of rows whose queens share a diagonal: as many columns apart as rows.
        clashes = [(i, j) for i in range(n) for j in range(i + 1, n) if abs(columns[i] - columns[j]) == j - i]
        if clashes:
            continue
        boards.append(board)
    return boards
