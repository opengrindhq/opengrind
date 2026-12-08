import heapq


def minimum_time(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    # If both neighbours of the start are still closed at second 1, there is nowhere to step.
    if grid[0][1] > 1 and grid[1][0] > 1:
        return -1
    best = [[float("inf")] * n for _ in range(m)]
    best[0][0] = 0
    heap = [(0, 0, 0)]  # (second, row, column)
    while heap:
        t, r, c = heapq.heappop(heap)
        if t > best[r][c]:
            continue
        if (r, c) == (m - 1, n - 1):
            return t
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < m and 0 <= nc < n:
                arrive = t + 1
                if grid[nr][nc] > arrive:
                    # Each step flips the parity of the second, so a closed cell is entered
                    # at the first second of the right parity that isn't before it opens.
                    arrive = grid[nr][nc] if (grid[nr][nc] - arrive) % 2 == 0 else grid[nr][nc] + 1
                if arrive < best[nr][nc]:
                    best[nr][nc] = arrive
                    heapq.heappush(heap, (arrive, nr, nc))
    return -1
