def shortest_distance(grid):
    m, n = len(grid), len(grid[0])
    buildings = [(r, c) for r in range(m) for c in range(n) if grid[r][c] == 1]
    best = -1
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 0:
                total = sum(abs(r - br) + abs(c - bc) for br, bc in buildings)
                if best == -1 or total < best:
                    best = total
    return best
