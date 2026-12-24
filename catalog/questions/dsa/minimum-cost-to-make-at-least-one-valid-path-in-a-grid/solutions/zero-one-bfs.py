from collections import deque


def min_cost(grid: list[list[int]]) -> int:
    m = len(grid)
    n = len(grid[0])
    dirs = [(0, 1), (0, -1), (1, 0), (-1, 0)]
    dist = [[float("inf")] * n for _ in range(m)]
    dist[0][0] = 0
    q = deque([(0, 0, 0)])  # cost, row, column

    while q:
        cost, r, c = q.popleft()
        if r == m - 1 and c == n - 1:
            return cost

        for d_idx, (dr, dc) in enumerate(dirs, 1):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n:
                weight = 0 if grid[r][c] == d_idx else 1
                new_cost = cost + weight
                if new_cost < dist[nr][nc]:
                    dist[nr][nc] = new_cost
                    if weight == 0:
                        q.appendleft((new_cost, nr, nc))
                    else:
                        q.append((new_cost, nr, nc))

    return int(dist[m - 1][n - 1])
