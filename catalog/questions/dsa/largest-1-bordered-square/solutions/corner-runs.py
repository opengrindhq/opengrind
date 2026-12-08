def largest1_bordered_square(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    # Runs of 1s ending at each cell (going left and up) and starting at each cell (going right and down).
    left = [[0] * cols for _ in range(rows)]
    up = [[0] * cols for _ in range(rows)]
    right = [[0] * cols for _ in range(rows)]
    down = [[0] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if grid[r][c]:
                left[r][c] = 1 + (left[r][c - 1] if c > 0 else 0)
                up[r][c] = 1 + (up[r - 1][c] if r > 0 else 0)
    for r in range(rows - 1, -1, -1):
        for c in range(cols - 1, -1, -1):
            if grid[r][c]:
                right[r][c] = 1 + (right[r][c + 1] if c + 1 < cols else 0)
                down[r][c] = 1 + (down[r + 1][c] if r + 1 < rows else 0)
    best = 0  # side length of the best square found so far
    for r in range(rows):
        for c in range(cols):
            size = min(right[r][c], down[r][c])
            while size > best:
                br, bc = r + size - 1, c + size - 1
                if min(left[br][bc], up[br][bc]) >= size:
                    best = size
                    break
                size -= 1
    return best * best
