from collections import deque


def min_cost_to_reach(grid: list[list[int]], x: int, y: int) -> int:
    rows, cols = len(grid), len(grid[0])
    if grid[0][0] == 0:
        return -1
    INF = 10 ** 9
    dist = [[INF] * cols for _ in range(rows)]
    dist[0][0] = 0
    dq = deque([(0, 0)])
    while dq:
        r, c = dq.popleft()
        for dr, dc in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 1:
                w = 1 if dr != 0 else 0
                nd = dist[r][c] + w
                if nd < dist[nr][nc]:
                    dist[nr][nc] = nd
                    if w == 0:
                        dq.appendleft((nr, nc))
                    else:
                        dq.append((nr, nc))
    return dist[x][y] if dist[x][y] < INF else -1
