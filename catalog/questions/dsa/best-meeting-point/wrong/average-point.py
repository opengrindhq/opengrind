def min_total_distance(grid):
    homes = [(r, c) for r in range(len(grid)) for c in range(len(grid[0])) if grid[r][c] == 1]
    k = len(homes)
    mr = sum(r for r, _ in homes) // k
    mc = sum(c for _, c in homes) // k
    return sum(abs(r - mr) + abs(c - mc) for r, c in homes)
