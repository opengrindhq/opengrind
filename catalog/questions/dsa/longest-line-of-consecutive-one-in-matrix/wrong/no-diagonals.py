def longest_line(mat):
    # Wrong on purpose: only runs across rows and down columns are counted.
    m, n = len(mat), len(mat[0])
    across = [[0] * n for _ in range(m)]
    down = [[0] * n for _ in range(m)]
    best = 0
    for i in range(m):
        for j in range(n):
            if mat[i][j] == 1:
                across[i][j] = (across[i][j - 1] if j > 0 else 0) + 1
                down[i][j] = (down[i - 1][j] if i > 0 else 0) + 1
                best = max(best, across[i][j], down[i][j])
    return best
