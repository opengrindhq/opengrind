def diagonal_sum(mat: list[list[int]]) -> int:
    n = len(mat)
    total = 0
    for r in range(n):
        for c in range(n):
            value = mat[r][c]
            on_first = r == c
            on_second = r + c == n - 1
            # One test for both diagonals, so a cell on both is still added once.
            if on_first or on_second:
                total += value
    return total
