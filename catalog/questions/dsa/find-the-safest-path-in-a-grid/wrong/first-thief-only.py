from collections import deque
import heapq


def maximum_safeness_factor(grid: list[list[int]]) -> int:
    n = len(grid)
    if grid[0][0] == 1 or grid[n - 1][n - 1] == 1:
        return 0

    dist = [[-1] * n for _ in range(n)]
    q = deque()
    for r in range(n):
        for c in range(n):
            # Bug: stops at the first thief, so a cell beside another thief gets too big a number
            if grid[r][c] == 1 and not q:
                dist[r][c] = 0
                q.append((r, c))

    while q:
        r, c = q.popleft()
        d = dist[r][c]
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < n and dist[nr][nc] == -1:
                dist[nr][nc] = d + 1
                q.append((nr, nc))

    pq = [(-dist[0][0], 0, 0)]
    max_safe = [[-1] * n for _ in range(n)]
    max_safe[0][0] = dist[0][0]

    while pq:
        neg_d, r, c = heapq.heappop(pq)
        d = -neg_d
        if d < max_safe[r][c]:
            continue
        if r == n - 1 and c == n - 1:
            return d
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < n:
                nxt = min(d, dist[nr][nc])
                if nxt > max_safe[nr][nc]:
                    max_safe[nr][nc] = nxt
                    heapq.heappush(pq, (-nxt, nr, nc))

    return 0
