def row_with_most_ones(mat):
    best_row, best_ones = -1, 0
    for r, row in enumerate(mat):
        ones = sum(row)
        if ones > best_ones:
            best_row, best_ones = r, ones
    return best_row
