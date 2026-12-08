from collections import deque


def shortest_distance(grid):
    m, n = len(grid), len(grid[0])
    buildings = sum(row.count(1) for row in grid)
    best = -1
    for sr in range(m):
        for sc in range(n):
            if grid[sr][sc] != 0:
                continue
            seen = {(sr, sc)}
            found = set()
            total = 0
            queue = deque([(sr, sc, 0)])
            while queue:
                x, y, d = queue.popleft()
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if not (0 <= nx < m and 0 <= ny < n) or (nx, ny) in seen:
                        continue
                    if grid[nx][ny] == 1:
                        if (nx, ny) not in found:
                            found.add((nx, ny))
                            total += d + 1
                    elif grid[nx][ny] == 0:
                        seen.add((nx, ny))
                        queue.append((nx, ny, d + 1))
            if len(found) == buildings and (best == -1 or total < best):
                best = total
    return best
