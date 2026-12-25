def diagonal_sum(mat: list[list[int]]) -> int:
    n = len(mat)
    total = 0
    for i in range(n):
        mirror = n - 1 - i
        first = mat[i][i]
        second = mat[i][mirror]
        total += first + second
    # For an odd size, the middle cell was added once for each diagonal.
    if n % 2 == 1:
        shared = mat[n // 2][n // 2]
        total -= shared
    return total
