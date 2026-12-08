def count_squares(matrix):
    # Wrong on purpose: counts horizontal runs of 1s, which are not all squares.
    total = 0
    for row in matrix:
        run = 0
        for cell in row:
            run = run + 1 if cell == 1 else 0
            total += run
    return total
