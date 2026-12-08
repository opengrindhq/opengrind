def max_matrix_sum(matrix):
    total = 0
    negatives = 0
    smallest = None
    for row in matrix:
        for x in row:
            size = abs(x)
            total += size
            if x < 0:
                negatives += 1
            if smallest is None or size < smallest:
                smallest = size
    # Each move flips two cells, so the count of negatives keeps its parity. An odd count leaves one
    # negative cell, and it is best to leave it on the smallest cell.
    if negatives % 2 == 0:
        return total
    return total - 2 * smallest
