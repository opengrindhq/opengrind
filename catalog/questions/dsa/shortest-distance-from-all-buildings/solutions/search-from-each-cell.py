def shortest_distance(grid):
    m, n = len(grid), len(grid[0])
    buildings = sum(row.count(1) for row in grid)
    best = -1
    for r in range(m):
        for c in range(n):
            if grid[r][c] != 0:
                continue
            seen = {(r, c)}
            found = {}  # each building met, with its distance from (r, c)
            total = 0
            queue = [(r, c, 0)]
            for x, y, steps in queue:  # front to back, while new cells join the back
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if not (0 <= nx < m and 0 <= ny < n):
                        continue
                    if grid[nx][ny] == 1 and (nx, ny) not in found:
                        found[(nx, ny)] = steps + 1  # a building is met, never walked through
                        total += steps + 1
                    elif grid[nx][ny] == 0 and (nx, ny) not in seen:
                        seen.add((nx, ny))
                        queue.append((nx, ny, steps + 1))
            if len(found) == buildings and (best == -1 or total < best):
                best = total
    return best
