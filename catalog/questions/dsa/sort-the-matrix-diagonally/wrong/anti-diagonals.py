from collections import defaultdict


def collect(mat: list[list[int]], groups: dict[int, list[int]]) -> None:
    for r in range(len(mat)):
        for c in range(len(mat[0])):
            key = r + c  # wrong: this groups cells going down and to the left
            groups[key].append(mat[r][c])


def diagonal_sort(mat: list[list[int]]) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    diagonals = defaultdict(list)
    collect(mat, diagonals)

    for d in diagonals.values():
        d.sort(reverse=True)

    result = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            key = r + c
            result[r][c] = diagonals[key].pop()

    return result
