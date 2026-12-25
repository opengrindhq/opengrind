def max_increase_keeping_skyline(grid: list[list[int]]) -> int:
    n = len(grid)
    total = 0
    for r in range(n):
        for c in range(n):
            # Look up the tallest in this building's row and column again for every building.
            row_tallest = max(grid[r])
            col_tallest = max(grid[i][c] for i in range(n))
            cap = min(row_tallest, col_tallest)
            gain = cap - grid[r][c]
            total += gain
    return total
