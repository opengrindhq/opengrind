def rotate_grid(grid: list[list[int]], k: int) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    result = [row[:] for row in grid]
    top, left = 0, 0
    bottom, right = m - 1, n - 1
    cells = [(top, c) for c in range(left, right)]
    cells += [(r, right) for r in range(top, bottom)]
    cells += [(bottom, c) for c in range(right, left, -1)]
    cells += [(r, left) for r in range(bottom, top, -1)]
    size = len(cells)
    values = [grid[r][c] for r, c in cells]
    shift = k % size
    for i, (r, c) in enumerate(cells):
        result[r][c] = values[(i + shift) % size]
    return result
