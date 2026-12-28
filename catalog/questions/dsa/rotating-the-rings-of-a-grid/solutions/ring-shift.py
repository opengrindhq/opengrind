def rotate_grid(grid: list[list[int]], k: int) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    result = [row[:] for row in grid]
    for layer in range(min(m, n) // 2):
        top, left = layer, layer
        bottom, right = m - 1 - layer, n - 1 - layer
        # The ring's cells in clockwise order, starting at the top-left corner.
        cells = [(top, c) for c in range(left, right)]
        cells += [(r, right) for r in range(top, bottom)]
        cells += [(bottom, c) for c in range(right, left, -1)]
        cells += [(r, left) for r in range(bottom, top, -1)]
        size = len(cells)
        values = [grid[r][c] for r, c in cells]
        shift = k % size
        for i, (r, c) in enumerate(cells):
            # After k turns, the value `shift` places ahead has arrived at this cell.
            source = (i + shift) % size
            result[r][c] = values[source]
    return result
