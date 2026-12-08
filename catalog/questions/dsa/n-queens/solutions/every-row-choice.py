import itertools


def solve_n_queens(n: int) -> list[list[str]]:
    boards = []
    for columns in itertools.product(range(n), repeat=n):
        if len(set(columns)) < n:
            continue
        if any(abs(columns[i] - columns[j]) == j - i for i in range(n) for j in range(i + 1, n)):
            continue
        boards.append(["." * c + "Q" + "." * (n - c - 1) for c in columns])
    return boards
