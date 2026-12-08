def is_toeplitz_matrix(matrix: list[list[int]]) -> bool:
    # Wrong on purpose: only the main diagonal, where row and column numbers are equal, is compared.
    n = min(len(matrix), len(matrix[0]))
    return all(matrix[i][i] == matrix[0][0] for i in range(n))
