import heapq


def min_time_to_reach(move_time):
    # Wrong on purpose: counts the one-second step before the wait, so the step can overlap the wait.
    rows, cols = len(move_time), len(move_time[0])
    earliest = [[float("inf")] * cols for _ in range(rows)]
    earliest[0][0] = 0
    queue = [(0, 0, 0)]
    while queue:
        now, i, j = heapq.heappop(queue)
        if (i, j) == (rows - 1, cols - 1):
            return now
        if now > earliest[i][j]:
            continue
        for x, y in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
            if 0 <= x < rows and 0 <= y < cols:
                opens = move_time[x][y]
                arrive = max(now + 1, opens)
                if arrive < earliest[x][y]:
                    earliest[x][y] = arrive
                    heapq.heappush(queue, (arrive, x, y))
    return -1
