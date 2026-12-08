def is_idempotent(matrix: list[list[int]]) -> bool:
    n = len(matrix)
    for i in range(n):
        for j in range(n):
            total = sum(matrix[i][k] * matrix[k][j] for k in range(n))
            if total != matrix[i][j]:
                return False
    return True
