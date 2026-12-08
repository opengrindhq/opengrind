def max_distance(grid: list[list[int]]) -> int:
    # Wrong on purpose: each water cell only looks for land in its own row and its own column.
    n = len(grid)
    best = -1
    for r in range(n):
        for c in range(n):
            if grid[r][c] != 0:
                continue
            distances = []
            for k in range(n):
                if grid[r][k] == 1:
                    distances.append(abs(c - k))
                if grid[k][c] == 1:
                    distances.append(abs(r - k))
            if distances:
                best = max(best, min(distances))
    return best
