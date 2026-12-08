def diagonal_sum(mat: list[list[int]]) -> int:
    n = len(mat)
    total = 0
    for i in range(n):
        total += mat[i][i] + mat[i][n - 1 - i]
    # For an odd size, the middle cell was added once for each diagonal.
    if n % 2 == 1:
        total -= mat[n // 2][n // 2]
    return total
