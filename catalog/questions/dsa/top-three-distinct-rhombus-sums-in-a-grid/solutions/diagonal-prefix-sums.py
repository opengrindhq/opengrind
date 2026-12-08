def get_biggest_three(grid):
    m, n = len(grid), len(grid[0])
    # Padded by one row and one column on each side, so every lookup stays inside the arrays.
    down_right = [[0] * (n + 2) for _ in range(m + 2)]
    down_left = [[0] * (n + 2) for _ in range(m + 2)]
    for i in range(1, m + 1):
        for j in range(1, n + 1):
            value = grid[i - 1][j - 1]
            down_right[i][j] = value + down_right[i - 1][j - 1]
            down_left[i][j] = value + down_left[i - 1][j + 1]
    sums = set()
    for r in range(1, m + 1):
        for c in range(1, n + 1):
            sums.add(grid[r - 1][c - 1])
            k = 1
            while r - k >= 1 and r + k <= m and c - k >= 1 and c + k <= n:
                # Four sides, each from its top or bottom corner, with the corner itself counted once.
                total = (down_right[r - 1][c + k - 1] - down_right[r - k - 1][c - 1]
                         + down_left[r + k - 1][c + 1] - down_left[r - 1][c + k + 1]
                         + down_right[r + k][c] - down_right[r][c - k]
                         + down_left[r][c - k] - down_left[r - k][c])
                sums.add(total)
                k += 1
    return sorted(sums, reverse=True)[:3]
