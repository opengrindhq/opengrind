def longest_line(mat):
    m, n = len(mat), len(mat[0])
    # Each table holds, for every cell, the run of ones that ends at that cell in one direction.
    across = [[0] * n for _ in range(m)]
    down = [[0] * n for _ in range(m)]
    down_right = [[0] * n for _ in range(m)]
    down_left = [[0] * n for _ in range(m)]
    best = 0
    for i in range(m):
        for j in range(n):
            if mat[i][j] != 1:
                continue
            across[i][j] = (across[i][j - 1] if j > 0 else 0) + 1
            down[i][j] = (down[i - 1][j] if i > 0 else 0) + 1
            down_right[i][j] = (down_right[i - 1][j - 1] if i > 0 and j > 0 else 0) + 1
            down_left[i][j] = (down_left[i - 1][j + 1] if i > 0 and j + 1 < n else 0) + 1
            best = max(best, across[i][j], down[i][j], down_right[i][j], down_left[i][j])
    return best
