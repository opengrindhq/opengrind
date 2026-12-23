from collections import deque


def num_enclaves(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    land = [(r, c) for r in range(m) for c in range(n) if grid[r][c] == 1]
    count = 0
    for r, c in land:
        # Search outward through land from this cell until some land cell lies on the edge.
        seen = {(r, c)}
        queue = deque([(r, c)])
        escaped = False
        while queue:
            y, x = queue.popleft()
            if y in (0, m - 1) or x in (0, n - 1):
                escaped = True
                break
            joined = [
                (ny, nx)
                for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1))
                if grid[ny][nx] == 1 and (ny, nx) not in seen
            ]
            seen.update(joined)
            queue.extend(joined)
        if not escaped:
            count += 1
    return count
