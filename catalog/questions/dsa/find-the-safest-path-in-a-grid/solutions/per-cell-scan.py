from collections import deque
import heapq


def maximum_safeness_factor(grid: list[list[int]]) -> int:
    n = len(grid)
    thieves = []
    for r in range(n):
        for c in range(n):
            if grid[r][c] == 1:
                thieves.append((r, c))
    dist = [[min(abs(r - tr) + abs(c - tc) for tr, tc in thieves) for c in range(n)] for r in range(n)]

    pq = [(-dist[0][0], 0, 0)]
    max_safe = [[-1] * n for _ in range(n)]
    max_safe[0][0] = dist[0][0]
    while pq:
        neg_d, r, c = heapq.heappop(pq)
        d = -neg_d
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
