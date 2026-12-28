def get_biggest_three(grid):
    m, n = len(grid), len(grid[0])
    # Padded by one row and one column on each side, so every lookup stays inside the arrays.
    down_right = [[0] * (n + 2) for _ in range(m + 2)]
    down_left = [[0] * (n + 2) for _ in range(m + 2)]
    for i in range(1, m + 1):
        for j in range(1, n + 1):
            value = grid[i - 1][j - 1]
            above_left, above_right = down_right[i - 1][j - 1], down_left[i - 1][j + 1]
            down_right[i][j] = value + above_left
            down_left[i][j] = value + above_right
    sums = set()
    # From here rows and columns count from 1, as in the padded arrays.
    for r in range(1, m + 1):
        for c in range(1, n + 1):
            sums.add(grid[r - 1][c - 1])
            k = 1
            while r - k >= 1 and r + k <= m and c - k >= 1 and c + k <= n:
                top, bottom, left, right = r - k, r + k, c - k, c + k
                # Each side is named after the one corner it counts, so no corner is counted twice.
                top_side = down_right[r - 1][right - 1] - down_right[top - 1][c - 1]
                right_side = down_left[bottom - 1][c + 1] - down_left[r - 1][right + 1]
                bottom_side = down_right[bottom][c] - down_right[r][left]
                left_side = down_left[r][left] - down_left[top][c]
                total = top_side + right_side + bottom_side + left_side
                sums.add(total)
                k += 1
    return sorted(sums, reverse=True)[:3]
