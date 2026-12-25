import heapq


def minimum_time(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    INF = float("inf")
    # If both neighbours of the start are still closed at second 1, there is nowhere to step.
    if grid[0][1] > 1 and grid[1][0] > 1:
        return -1
    best = [[INF] * n for _ in range(m)]  # the earliest second you can stand on each cell
    best[0][0] = 0
    heap = [(0, 0, 0)]  # (second, row, column)
    while heap:
        t, r, c = heapq.heappop(heap)
        found = []  # the cells given a second from here: row, column, step, opens, arrive
        if t > best[r][c]:
            continue
        if (r, c) == (m - 1, n - 1):
            return t
        step = t + 1  # the first second you could step to a neighbour
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < m and 0 <= nc < n:
                opens = grid[nr][nc]
                arrive = step
                if opens > step:
                    # Stepping back and forth costs two seconds at a time, so a closed cell is
                    # entered when it opens if that is an even wait, and one second later if not.
                    arrive = opens if (opens - step) % 2 == 0 else opens + 1
                if arrive < best[nr][nc]:
                    found.append((nr, nc, step, opens, arrive))
                    best[nr][nc] = arrive
                    heapq.heappush(heap, (arrive, nr, nc))
    return -1
