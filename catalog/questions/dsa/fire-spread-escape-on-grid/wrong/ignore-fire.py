from collections import deque


def escape_time(grid: list[list[int]], x: int, y: int) -> int:
    # Wrong on purpose: the fire is only the cells that start burning; it never spreads.
    n, m = len(grid), len(grid[0])
    dist = [[-1] * m for _ in range(n)]
    dist[x][y] = 0
    queue = deque([(x, y)])
    while queue:
        r, c = queue.popleft()
        on_edge = r in (0, n - 1) or c in (0, m - 1)
        is_corner = r in (0, n - 1) and c in (0, m - 1)
        if on_edge and not is_corner:
            return dist[r][c]
        arrival = dist[r][c] + 1
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < m and dist[nr][nc] == -1 and grid[nr][nc] == 1:
                dist[nr][nc] = arrival
                queue.append((nr, nc))
    return -1
