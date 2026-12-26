def is_idempotent(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: the row stops at the first 0, so the numbers after it never add their terms.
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
