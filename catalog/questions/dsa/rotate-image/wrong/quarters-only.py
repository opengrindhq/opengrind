def rotate(matrix):
    size = len(matrix)
    for row in range(size // 2):
        for col in range(size // 2):
            top = matrix[row][col]
            matrix[row][col] = matrix[size - 1 - col][row]
            matrix[size - 1 - col][row] = matrix[size - 1 - row][size - 1 - col]
            matrix[size - 1 - row][size - 1 - col] = matrix[col][size - 1 - row]
            matrix[col][size - 1 - row] = top
