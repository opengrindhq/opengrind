def diagonal_sum(mat: list[list[int]]) -> int:
    n = len(mat)
    total = 0
    for r in range(n):
        for c in range(n):
            if r == c or r + c == n - 1:
                total += mat[r][c]
    return total
