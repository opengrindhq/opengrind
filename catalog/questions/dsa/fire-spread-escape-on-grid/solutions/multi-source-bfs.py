from collections import deque


def escape_time(grid: list[list[int]], x: int, y: int) -> int:
    n, m = len(grid), len(grid[0])
    never = n * m + 1
    # The fire time of every cell: the second it catches fire, or never.
    fire = [[never] * m for _ in range(n)]
    queue = deque()
    for r in range(n):
        for c in range(m):
            if grid[r][c] == 0:
                fire[r][c] = 0
                queue.append((r, c))
    while queue:
        r, c = queue.popleft()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < m and fire[nr][nc] == never:
                fire[nr][nc] = fire[r][c] + 1
                queue.append((nr, nc))

    # The person's search: a cell is entered only when the arrival is before its fire time.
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
            if 0 <= nr < n and 0 <= nc < m and dist[nr][nc] == -1 and arrival < fire[nr][nc]:
                dist[nr][nc] = arrival
                queue.append((nr, nc))
    return -1
