def search_matrix(matrix, target):
    for row in range(len(matrix)):
        for col in range(len(matrix[row])):
            value = matrix[row][col]
            if value == target:
                return True
    return False
