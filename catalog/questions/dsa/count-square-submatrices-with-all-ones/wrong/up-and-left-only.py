def count_squares(matrix):
    # Wrong on purpose: the best square ignores the diagonal neighbour.
    rows, cols = len(matrix), len(matrix[0])
    best = [[0] * cols for _ in range(rows)]
    total = 0
    for r in range(rows):
        for c in range(cols):
            if matrix[r][c] == 0:
                continue
            if r == 0 or c == 0:
                best[r][c] = 1
            else:
                best[r][c] = 1 + min(best[r - 1][c], best[r][c - 1])
            total += best[r][c]
    return total
