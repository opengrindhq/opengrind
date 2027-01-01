import heapq


def min_time_to_reach(move_time):
    rows, cols = len(move_time), len(move_time[0])
    INF = float("inf")
    earliest = [[INF] * cols for _ in range(rows)]
    earliest[0][0] = 0
    queue = [(0, 0, 0)]
    while queue:
        now, i, j = heapq.heappop(queue)
        tried = []  # each neighbour looked at: row, column, opens, start, arrive, the arrival it had
        if (i, j) == (rows - 1, cols - 1):
            return now
        if now > earliest[i][j]:
            continue
        for x, y in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
            if 0 <= x < rows and 0 <= y < cols:
                opens = move_time[x][y]
                start = max(now, opens)  # wait until the room opens
                arrive = start + 1  # then spend one second stepping in
                tried.append((x, y, opens, start, arrive, earliest[x][y]))
                if arrive < earliest[x][y]:
                    earliest[x][y] = arrive
                    heapq.heappush(queue, (arrive, x, y))
    return -1
