def is_special(mat: list[list[int]], i: int, j: int) -> bool:
    # Read along row i, then down column j, for a 1 other than this one.
    for c in range(len(mat[0])):
        if c != j and mat[i][c] == 1:
            return False
    for r in range(len(mat)):
        if r != i and mat[r][j] == 1:
            return False
    return True


def num_special(mat: list[list[int]]) -> int:
    m, n = len(mat), len(mat[0])
    count = 0
    for i in range(m):
        for j in range(n):
            if mat[i][j] == 1 and is_special(mat, i, j):
                count += 1
    return count
