def max_matrix_sum(matrix):
    # Wrong on purpose: when the count is odd, the cell left negative is taken from the negative cells only.
    total = 0
    negatives = 0
    smallest = None
    for row in matrix:
        for x in row:
            total += abs(x)
            if x < 0:
                negatives += 1
                if smallest is None or -x < smallest:
                    smallest = -x
    if negatives % 2 == 0:
        return total
    return total - 2 * smallest
