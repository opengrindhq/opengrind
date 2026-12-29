import heapq


def min_time_to_reach(move_time: list[list[int]]) -> int:
    rows, cols = len(move_time), len(move_time[0])
    # best[r][c][p]: earliest second in room (r, c) after p moves, counted mod 2, where p = 0 means the next step costs 1.
    INF = float("inf")
    best = [[[INF, INF] for _ in range(cols)] for _ in range(rows)]
    best[0][0][0] = 0
    heap = [(0, 0, 0, 0)]  # time, row, column, parity
    while heap:
        time, r, c, parity = heapq.heappop(heap)
        found = []  # the rooms given an arrival by this pass: row, column, opens, start, step, arrive
        if time > best[r][c][parity]:
            continue
        if r == rows - 1 and c == cols - 1:
            return time
        step = 1 if parity == 0 else 2
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                opens = move_time[nr][nc]
                start = max(time, opens)  # wait for the room to open
                arrive = start + step
                nparity = 1 - parity
                if arrive < best[nr][nc][nparity]:
                    found.append((nr, nc, opens, start, step, arrive))
                    best[nr][nc][nparity] = arrive
                    heapq.heappush(heap, (arrive, nr, nc, nparity))
    return -1
