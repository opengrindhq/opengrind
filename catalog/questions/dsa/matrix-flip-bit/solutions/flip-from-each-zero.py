def flip_from(after: list[list[int]], i: int, j: int) -> int:
    fresh = 0
    for k in range(len(after)):
        if after[i][k] == 1:  # a 1 in the zero's row that is not flipped yet
            after[i][k] = 0
            fresh += 1
        if after[k][j] == 1:  # a 1 in the zero's column that is not flipped yet
            after[k][j] = 0
            fresh += 1
    return fresh


def count_flips(matrix: list[list[int]]) -> int:
    n = len(matrix)
    after = [row[:] for row in matrix]  # flip on a copy, so the original zeros stay readable
    total = 0
    for i in range(n):
        for j in range(n):
            if matrix[i][j] == 0:
                total += flip_from(after, i, j)
    return total
