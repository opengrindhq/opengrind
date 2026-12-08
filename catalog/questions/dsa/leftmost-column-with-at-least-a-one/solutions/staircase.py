def leftmost_column(matrix):
    rows, cols = matrix.dimensions()
    row, col, best = 0, cols - 1, -1
    while row < rows and col >= 0:
        if matrix.get(row, col) == 1:
            best = col
            col -= 1
        else:
            row += 1
    return best
