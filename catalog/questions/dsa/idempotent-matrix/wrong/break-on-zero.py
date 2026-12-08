def is_idempotent(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: the inner loop stops at the first zero entry instead of skipping it.
    n = len(matrix)
    for i in range(n):
        row = [0] * n
        for k in range(n):
            a = matrix[i][k]
            if a == 0:
                break
            for j in range(n):
                row[j] += a * matrix[k][j]
        if row != matrix[i]:
            return False
    return True
