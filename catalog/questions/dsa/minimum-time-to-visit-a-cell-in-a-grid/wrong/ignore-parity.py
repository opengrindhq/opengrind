import heapq


def minimum_time(grid: list[list[int]]) -> int:
    # Wrong on purpose: a closed cell is entered the moment it opens, ignoring that every step
    # flips the parity of the second.
    m, n = len(grid), len(grid[0])
    dist = [[float("inf")] * n for _ in range(m)]
    dist[0][0] = 0
    heap = [(0, 0, 0)]
    while heap:
        t, r, c = heapq.heappop(heap)
        if t > dist[r][c]:
            continue
        if (r, c) == (m - 1, n - 1):
            return t
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < m and 0 <= nc < n:
                arrive = max(t + 1, grid[nr][nc])
                if arrive < dist[nr][nc]:
                    dist[nr][nc] = arrive
                    heapq.heappush(heap, (arrive, nr, nc))
    return -1
