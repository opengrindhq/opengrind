def leftmost_column(matrix):
    # Walks from the top right and returns the first one it finds, without looking further left.
    rows, cols = matrix.dimensions()
    row, col = 0, cols - 1
    while row < rows and col >= 0:
        if matrix.get(row, col) == 1:
            return col
        row += 1
    return -1
