from collections import deque


def min_cost(grid: list[list[int]]) -> int:
    m = len(grid)
    n = len(grid[0])
    dirs = [(0, 1), (0, -1), (1, 0), (-1, 0)]
    dist = [[float("inf")] * n for _ in range(m)]
    dist[0][0] = 0
    q = deque([(0, 0)])

    while q:
        r, c = q.popleft()
        if r == m - 1 and c == n - 1:
            return int(dist[r][c])
        cur_dir = grid[r][c]
        for d_idx, (dr, dc) in enumerate(dirs, 1):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n:
                weight = 0 if cur_dir == d_idx else 1
                if dist[r][c] + weight < dist[nr][nc]:
                    dist[nr][nc] = dist[r][c] + weight
                    q.append((nr, nc))

    return int(dist[m - 1][n - 1])
