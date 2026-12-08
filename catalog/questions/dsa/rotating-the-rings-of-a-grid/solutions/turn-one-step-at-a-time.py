def rotate_grid(grid: list[list[int]], k: int) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    result = [row[:] for row in grid]
    for _ in range(k):
        for layer in range(min(m, n) // 2):
            top, left = layer, layer
            bottom, right = m - 1 - layer, n - 1 - layer
            cells = [(top, c) for c in range(left, right)]
            cells += [(r, right) for r in range(top, bottom)]
            cells += [(bottom, c) for c in range(right, left, -1)]
            cells += [(r, left) for r in range(bottom, top, -1)]
            values = [result[r][c] for r, c in cells]
            size = len(cells)
            for i, (r, c) in enumerate(cells):
                result[r][c] = values[(i + 1) % size]
    return result
