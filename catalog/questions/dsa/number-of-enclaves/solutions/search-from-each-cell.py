from collections import deque


def num_enclaves(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    count = 0
    for si in range(m):
        for sj in range(n):
            if grid[si][sj] != 1:
                continue
            # Search outward through land from this cell until some land cell lies on the edge.
            seen = {(si, sj)}
            queue = deque([(si, sj)])
            escaped = False
            while queue and not escaped:
                i, j = queue.popleft()
                if i in (0, m - 1) or j in (0, n - 1):
                    escaped = True
                    break
                for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    a, b = i + di, j + dj
                    if 0 <= a < m and 0 <= b < n and grid[a][b] == 1 and (a, b) not in seen:
                        seen.add((a, b))
                        queue.append((a, b))
            if not escaped:
                count += 1
    return count
