def rotate_grid(grid: list[list[int]], k: int) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    result = [row[:] for row in grid]
    for turn in range(1, k + 1):
        for layer in range(min(m, n) // 2):
            top, left = layer, layer
            bottom, right = m - 1 - layer, n - 1 - layer
            # The ring's cells in clockwise order, starting at the top-left corner.
            cells = [(top, c) for c in range(left, right)]
            cells += [(r, right) for r in range(top, bottom)]
            cells += [(bottom, c) for c in range(right, left, -1)]
            cells += [(r, left) for r in range(bottom, top, -1)]
            values = [result[r][c] for r, c in cells]
            # Each cell takes the value one place ahead of it. The last cell takes the first value.
            for (r, c), value in zip(cells, values[1:] + values[:1]):
                result[r][c] = value
    return result
