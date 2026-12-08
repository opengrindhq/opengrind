def maximal_square(matrix):
    # Wrong on purpose: the table takes the smallest of the cell above and the cell to the left only.
    rows = len(matrix)
    cols = len(matrix[0])
    side = [[0] * cols for _ in range(rows)]
    best = 0
    for r in range(rows):
        for c in range(cols):
            if matrix[r][c] == "1":
                up = side[r - 1][c] if r > 0 else 0
                left = side[r][c - 1] if c > 0 else 0
                side[r][c] = min(up, left) + 1
                best = max(best, side[r][c])
    return best * best
