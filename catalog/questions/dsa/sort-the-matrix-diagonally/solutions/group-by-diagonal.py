from collections import defaultdict


def collect(mat: list[list[int]], groups: dict[int, list[int]]) -> None:
    for r in range(len(mat)):
        for c in range(len(mat[0])):
            key = r - c  # the same for every cell on one diagonal
            groups[key].append(mat[r][c])


def order(diagonals: dict[int, list[int]]) -> None:
    for d in diagonals.values():
        d.sort(reverse=True)  # smallest last, where pop() takes it


def diagonal_sort(mat: list[list[int]]) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    diagonals = defaultdict(list)
    collect(mat, diagonals)
    order(diagonals)

    result = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            key = r - c
            value = diagonals[key].pop()
            result[r][c] = value

    return result
