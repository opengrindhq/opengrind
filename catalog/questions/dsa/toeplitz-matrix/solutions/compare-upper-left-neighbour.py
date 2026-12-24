def is_toeplitz_matrix(matrix: list[list[int]]) -> bool:
    # The top row and the left column have no cell before them on their diagonal, so start at 1.
    for i in range(1, len(matrix)):
        for j in range(1, len(matrix[0])):
            before = matrix[i - 1][j - 1]
            value = matrix[i][j]
            if value != before:
                return False
    return True
