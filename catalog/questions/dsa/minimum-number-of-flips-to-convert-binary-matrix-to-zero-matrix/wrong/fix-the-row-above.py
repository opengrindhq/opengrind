def min_flips(mat: list[list[int]]) -> int:
    # Wrong on purpose: it assumes no cell in the top row ever needs a press.
    m, n = len(mat), len(mat[0])
    grid = [row[:] for row in mat]
    presses = 0

    def press(i, j):
        for di, dj in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1)):
            r, c = i + di, j + dj
            if 0 <= r < m and 0 <= c < n:
                grid[r][c] ^= 1

    for i in range(1, m):
        for j in range(n):
            if grid[i - 1][j]:
                press(i, j)
                presses += 1
    if all(v == 0 for row in grid for v in row):
        return presses
    return -1
