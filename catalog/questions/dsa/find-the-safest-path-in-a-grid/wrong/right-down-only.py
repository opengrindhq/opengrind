from collections import deque


def maximum_safeness_factor(grid: list[list[int]]) -> int:
    n = len(grid)
    dist = [[-1] * n for _ in range(n)]
    q = deque()
    for r in range(n):
        for c in range(n):
            if grid[r][c] == 1:
                dist[r][c] = 0
                q.append((r, c))

    while q:
        r, c = q.popleft()
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < n and dist[nr][nc] == -1:
                dist[nr][nc] = dist[r][c] + 1
                q.append((nr, nc))

    # Bug: only moves right or down, so a detour that goes up or left is never tried
    best = [[0] * n for _ in range(n)]
    for r in range(n):
        for c in range(n):
            if r == 0 and c == 0:
                best[r][c] = dist[0][0]
                continue
            prev = max(best[r - 1][c] if r > 0 else -1, best[r][c - 1] if c > 0 else -1)
            best[r][c] = min(prev, dist[r][c])
    return best[n - 1][n - 1]
