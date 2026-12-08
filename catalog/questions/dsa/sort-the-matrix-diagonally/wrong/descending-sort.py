from collections import defaultdict


def diagonal_sort(mat: list[list[int]]) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    diagonals = defaultdict(list)

    for r in range(m):
        for c in range(n):
            diagonals[r - c].append(mat[r][c])

    for d in diagonals.values():
        d.sort()  # Ascending sort, so pop() removes largest first, yielding descending order

    result = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            result[r][c] = diagonals[r - c].pop()

    return result
