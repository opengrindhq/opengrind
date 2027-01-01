def min_time_to_reach(move_time):
    rows, cols = len(move_time), len(move_time[0])
    INF = float("inf")
    on_route = [[False] * cols for _ in range(rows)]

    # The earliest second in the last room, from room (i, j) at second now.
    def walk(i: int, j: int, now: int) -> float:
        at_end = i == rows - 1 and j == cols - 1
        if at_end:
            return now
        on_route[i][j] = True
        earliest = INF
        for x, y in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
            if 0 <= x < rows and 0 <= y < cols and not on_route[x][y]:
                start = max(now, move_time[x][y])  # wait for the room to open
                earliest = min(earliest, walk(x, y, start + 1))
        on_route[i][j] = False
        return earliest

    return walk(0, 0, 0)
