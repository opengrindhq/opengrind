def island_perimeter(grid: list[list[int]]) -> int:
    # Wrong on purpose: counts only the sides that touch water inside the grid, leaving out the grid's own edge.
    rows, cols = len(grid), len(grid[0])
    total = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 1:
                for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 0:
                        total += 1
    return total
