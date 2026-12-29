def min_flips(mat: list[list[int]]) -> int:
    # Wrong on purpose: it presses each 1 as the scan meets it, though a later press can turn an earlier cell back on.
    m, n = len(mat), len(mat[0])
    grid = [row[:] for row in mat]
    presses = 0
    undone = []
    for cell in range(m * n):
        i, j = divmod(cell, n)
        value = grid[i][j]
        if value == 1:
            presses += 1
            for r, c in ((i, j), (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
                if 0 <= r < m and 0 <= c < n:
                    grid[r][c] ^= 1
        # The cells already scanned that hold a 1 again.
        undone = [k for k in range(cell + 1) if grid[k // n][k % n] == 1]
    return -1 if undone else presses
