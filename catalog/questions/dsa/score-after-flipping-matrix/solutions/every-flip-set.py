def matrix_score(grid):
    m, n = len(grid), len(grid[0])
    best = 0
    # Bit i of row_mask says whether row i is flipped, and bit j of col_mask does the same for column j.
    for row_mask in range(1 << m):
        row_best = 0
        for col_mask in range(1 << n):
            total = 0
            for i in range(m):
                row_flip = (row_mask >> i) & 1
                total += sum((grid[i][j] ^ row_flip ^ ((col_mask >> j) & 1)) << (n - 1 - j) for j in range(n))
            row_best = max(row_best, total)
        best = max(best, row_best)
    return best
