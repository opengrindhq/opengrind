def largest1_bordered_square(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # Consecutive ones that end at each cell, coming from its left and from above.
    left = [[0] * cols for _ in range(rows)]
    up = [[0] * cols for _ in range(rows)]
    # Consecutive ones that start at each cell, going right and going down, and the smaller of the two.
    right = [[0] * cols for _ in range(rows)]
    down = [[0] * cols for _ in range(rows)]
    limit = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if grid[r][c]:
                left[r][c] = (left[r][c - 1] if c > 0 else 0) + 1
                up[r][c] = (up[r - 1][c] if r > 0 else 0) + 1
    for i in range(rows - 1, -1, -1):
        for j in range(cols - 1, -1, -1):
            if grid[i][j]:
                right[i][j] = (right[i][j + 1] if j + 1 < cols else 0) + 1
                down[i][j] = (down[i + 1][j] if i + 1 < rows else 0) + 1
                limit[i][j] = min(right[i][j], down[i][j])
    best = 0  # side length of the largest bordered square found so far
    for row in range(rows):
        for col in range(cols):
            size = limit[row][col]
            while size > best:
                far_row, far_col = row + size - 1, col + size - 1
                across, upward = left[far_row][far_col], up[far_row][far_col]
                reach = min(across, upward)
                if reach >= size:
                    best = size
                    break
                size -= 1
    return best * best
