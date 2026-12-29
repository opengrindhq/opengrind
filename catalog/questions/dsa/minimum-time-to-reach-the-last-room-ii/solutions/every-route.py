def min_time_to_reach(move_time: list[list[int]]) -> int:
    rows, cols = len(move_time), len(move_time[0])
    INF = float("inf")
    on_route = [[False] * cols for _ in range(rows)]

    # The earliest second in the last room, from room (r, c) at second time, when the next step costs step.
    def walk(r: int, c: int, time: int, step: int) -> float:
        at_end = r == rows - 1 and c == cols - 1
        if at_end:
            return time
        on_route[r][c] = True
        earliest = INF
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols and not on_route[nr][nc]:
                start = max(time, move_time[nr][nc])  # wait for the room to open
                earliest = min(earliest, walk(nr, nc, start + step, 3 - step))
        on_route[r][c] = False
        return earliest

    return walk(0, 0, 0, 1)
