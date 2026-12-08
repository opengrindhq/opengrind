def color_border(grid: list[list[int]], row: int, col: int, color: int) -> list[list[int]]:
    # Wrong on purpose: paints each border square as soon as it is found, so later checks see the new color.
    m, n = len(grid), len(grid[0])
    start = grid[row][col]
    seen = {(row, col)}
    stack = [(row, col)]
    while stack:
        r, c = stack.pop()
        inside = [(r + dr, c + dc) for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1))
                  if 0 <= r + dr < m and 0 <= c + dc < n]
        if len(inside) < 4 or any(grid[nr][nc] != start for nr, nc in inside):
            grid[r][c] = color
        for nr, nc in inside:
            if (nr, nc) not in seen and grid[nr][nc] == start:
                seen.add((nr, nc))
                stack.append((nr, nc))
    return grid
