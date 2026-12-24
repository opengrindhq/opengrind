def leftmost_column(matrix):
    rows, cols = matrix.dimensions()
    row, col, best = 0, cols - 1, -1
    while row < rows and col >= 0:
        cell = matrix.get(row, col)
        if cell == 1:
            best = col  # this column has a one, so only columns further left can beat it
            col -= 1
        else:
            row += 1  # everything left of a zero is zero too, so this row is done
    return best
