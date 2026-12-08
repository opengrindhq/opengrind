def matrix_score(grid):
    m, n = len(grid), len(grid[0])
    best = 0
    for row_mask in range(1 << m):
        for col_mask in range(1 << n):
            total = 0
            for i in range(m):
                value = 0
                for j in range(n):
                    bit = grid[i][j] ^ ((row_mask >> i) & 1) ^ ((col_mask >> j) & 1)
                    value = value * 2 + bit
                total += value
            best = max(best, total)
    return best
