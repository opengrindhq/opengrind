def diagonal_sum(mat: list[list[int]]) -> int:
    # Wrong on purpose: a one by one grid skips the shared-cell correction.
    n = len(mat)
    total = 0
    for i in range(n):
        total += mat[i][i] + mat[i][n - 1 - i]
    if n % 2 == 1 and n > 1:
        total -= mat[n // 2][n // 2]
    return total
