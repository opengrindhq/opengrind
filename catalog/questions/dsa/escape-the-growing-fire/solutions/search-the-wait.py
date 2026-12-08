from collections import deque

FOREVER = 10 ** 9
UNREACHED = 2 * 10 ** 9


def maximum_minutes(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])

    # fire[r][c]: the minute the fire reaches the cell if it starts now.
    fire = [[UNREACHED] * cols for _ in range(rows)]
    queue = deque()
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 1:
                fire[r][c] = 0
                queue.append((r, c))
    while queue:
        r, c = queue.popleft()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != 2 and fire[nr][nc] == UNREACHED:
                fire[nr][nc] = fire[r][c] + 1
                queue.append((nr, nc))

    def can_wait(wait: int) -> bool:
        # Walk from the start after waiting `wait` minutes. Entering a cell at minute t is fine only if
        # the fire gets there later; the safehouse may be reached in the same minute the fire arrives.
        if wait >= fire[0][0]:
            return False
        steps = [[-1] * cols for _ in range(rows)]
        steps[0][0] = 0
        queue = deque([(0, 0)])
        while queue:
            r, c = queue.popleft()
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if not (0 <= nr < rows and 0 <= nc < cols) or grid[nr][nc] == 2 or steps[nr][nc] != -1:
                    continue
                arrive = wait + steps[r][c] + 1
                if (nr, nc) == (rows - 1, cols - 1):
                    if arrive <= fire[nr][nc]:
                        return True
                elif arrive < fire[nr][nc]:
                    steps[nr][nc] = steps[r][c] + 1
                    queue.append((nr, nc))
        return False

    if not can_wait(0):
        return -1
    if can_wait(FOREVER):
        return FOREVER
    # Any wait of rows * cols minutes or more is no safer than waiting forever, which already failed.
    low, high = 0, rows * cols
    while high - low > 1:
        middle = (low + high) // 2
        if can_wait(middle):
            low = middle
        else:
            high = middle
    return low
