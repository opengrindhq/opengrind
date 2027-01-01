from math import inf

FOREVER = 10 ** 9


def maximum_minutes(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    safehouse = (rows - 1, cols - 1)

    # fire[r][c]: the minute the fire reaches the cell if it starts now; inf if it never does.
    fire = [[0 if cell == 1 else inf for cell in row] for row in grid]
    burning = {(r, c) for r in range(rows) for c in range(cols) if grid[r][c] == 1}
    minute = 0
    while burning:
        minute += 1
        # The cells beside a burning one that are not walls and have no fire time yet.
        burning = {
            (nr, nc)
            for r, c in burning
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1))
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != 2 and fire[nr][nc] == inf
        }
        for r, c in burning:
            fire[r][c] = minute

    def walk(wait: int) -> list[list[int | None]]:
        # Wait, then walk. Returns the minute you arrive at each cell, or None where you don't get in time.
        arrive = [[None] * cols for _ in range(rows)]
        if wait >= fire[0][0]:
            return arrive  # the fire reached the start while you waited
        arrive[0][0] = minute = wait
        front = {(0, 0)}
        while front and safehouse not in front:
            minute += 1
            # The new cells you get to before the fire, or together with it at the safehouse.
            front = {
                (nr, nc)
                for r, c in front
                for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1))
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != 2 and arrive[nr][nc] is None
                and (minute < fire[nr][nc] or (nr, nc) == safehouse and minute == fire[nr][nc])
            }
            for r, c in front:
                arrive[r][c] = minute
        return arrive

    arrive = walk(0)
    if arrive[rows - 1][cols - 1] is None:
        return -1
    if walk(FOREVER)[rows - 1][cols - 1] is not None:
        return FOREVER
    # Waiting rows * cols minutes outlasts every fire time, so it fails just as waiting forever does.
    low, high = 0, rows * cols
    while high - low > 1:
        middle = (low + high) // 2
        arrive = walk(middle)
        if arrive[rows - 1][cols - 1] is not None:
            low = middle  # every shorter wait works too
        else:
            high = middle  # every longer wait fails too
    return low
