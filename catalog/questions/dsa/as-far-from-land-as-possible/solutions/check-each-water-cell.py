def max_distance(grid: list[list[int]]) -> int:
    n = len(grid)
    land = [(r, c) for r in range(n) for c in range(n) if grid[r][c] == 1]
    water = [(r, c) for r in range(n) for c in range(n) if grid[r][c] == 0]
    if not land or not water:
        return -1
    dist = [[0 if cell == 1 else -1 for cell in row] for row in grid]
    farthest = 0
    for r, c in water:
        distances = [abs(r - lr) + abs(c - lc) for lr, lc in land]
        dist[r][c] = min(distances)  # only the nearest land counts
        farthest = max(farthest, dist[r][c])
    return farthest
