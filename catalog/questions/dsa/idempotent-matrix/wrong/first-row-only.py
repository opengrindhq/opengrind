def is_idempotent(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: only the first row of the product is compared.
    n = len(matrix)
    for j in range(n):
        if sum(matrix[0][k] * matrix[k][j] for k in range(n)) != matrix[0][j]:
            return False
    return True
