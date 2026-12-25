def check_valid(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: only checks that every row and column adds up to 1 + 2 + ... + n.
    n = len(matrix)
    target = n * (n + 1) // 2
    for i in range(n):
        row = matrix[i]
        col = [matrix[r][i] for r in range(n)]
        row_sum = sum(row)
        col_sum = sum(col)
        if row_sum != target or col_sum != target:
            return False
    return True
