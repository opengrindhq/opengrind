def row_with_most_ones(mat):
    best_row, best_ones = -1, 0
    for r, row in enumerate(mat):
        width = len(row)
        # A row can only beat the best so far if the cell that would have to be 1 is a 1.
        j = width - best_ones - 1
        if j < 0 or row[j] == 0:
            continue
        ones = best_ones + 1
        while ones < width and row[width - ones - 1] == 1:
            ones += 1
        best_row, best_ones = r, ones
    return best_row
