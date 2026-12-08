import heapq


def min_time_to_reach(move_time: list[list[int]]) -> int:
    # Wrong on purpose: the step starts at once and ignores when the room opens.
    rows, cols = len(move_time), len(move_time[0])
    INF = float("inf")
    best = [[[INF, INF] for _ in range(cols)] for _ in range(rows)]
    best[0][0][0] = 0
    heap = [(0, 0, 0, 0)]
    while heap:
        time, r, c, parity = heapq.heappop(heap)
        if time > best[r][c][parity]:
            continue
        if r == rows - 1 and c == cols - 1:
            return time
        step = 1 if parity == 0 else 2
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                arrive = time + step
                nparity = 1 - parity
                if arrive < best[nr][nc][nparity]:
                    best[nr][nc][nparity] = arrive
                    heapq.heappush(heap, (arrive, nr, nc, nparity))
    return -1
