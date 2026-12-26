def is_idempotent(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: only the diagonal of the product is compared.
    n = len(matrix)
    for i in range(n):
        total = sum(matrix[i][k] * matrix[k][i] for k in range(n))
        if total != matrix[i][i]:
            return False
    return True
