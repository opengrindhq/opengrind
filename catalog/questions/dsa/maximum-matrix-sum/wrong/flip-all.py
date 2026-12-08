def max_matrix_sum(matrix):
    # Wrong on purpose: every negative number is turned positive, whatever the count.
    return sum(abs(x) for row in matrix for x in row)
