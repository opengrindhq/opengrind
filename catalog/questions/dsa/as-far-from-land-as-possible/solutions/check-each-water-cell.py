def max_distance(grid: list[list[int]]) -> int:
    n = len(grid)
    land = [(r, c) for r in range(n) for c in range(n) if grid[r][c] == 1]
    water = [(r, c) for r in range(n) for c in range(n) if grid[r][c] == 0]
    if not land or not water:
        return -1
    best = 0
    for r, c in water:
        nearest = min(abs(r - lr) + abs(c - lc) for lr, lc in land)
        best = max(best, nearest)
    return best
