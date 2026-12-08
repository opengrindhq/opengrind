import heapq


def minimum_time(grid: list[list[int]]) -> int:
    # Wrong on purpose: when a cell is closed, it is entered one second after it opens, even when
    # the right parity would let you enter it on the opening second.
    m, n = len(grid), len(grid[0])
    if grid[0][1] > 1 and grid[1][0] > 1:
        return -1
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
                arrive = t + 1 if grid[nr][nc] <= t + 1 else grid[nr][nc] + 1
                if arrive < dist[nr][nc]:
                    dist[nr][nc] = arrive
                    heapq.heappush(heap, (arrive, nr, nc))
    return -1
