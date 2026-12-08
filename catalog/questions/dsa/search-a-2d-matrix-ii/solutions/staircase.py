def search_matrix(matrix, target):
    row, col = 0, len(matrix[0]) - 1
    while row < len(matrix) and col >= 0:
        value = matrix[row][col]
        if value == target:
            return True
        # A bigger value rules out its column; a smaller one rules out its row.
        if value > target:
            col -= 1
        else:
            row += 1
    return False
