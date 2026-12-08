def search_matrix(matrix, target):
    return any(value == target for row in matrix for value in row)
