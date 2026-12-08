def diagonal_sum(mat: list[list[int]]) -> int:
    # Wrong on purpose: the shared center cell is added once for each diagonal.
    n = len(mat)
    total = 0
    for i in range(n):
        total += mat[i][i] + mat[i][n - 1 - i]
    return total
