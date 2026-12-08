from collections import deque

FOREVER = 10 ** 9
UNREACHED = 2 * 10 ** 9


def maximum_minutes(grid: list[list[int]]) -> int:
    # Wrong on purpose: treats the safehouse like every other cell, so the fire must arrive strictly later.
    rows, cols = len(grid), len(grid[0])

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
                if arrive < fire[nr][nc]:
                    if (nr, nc) == (rows - 1, cols - 1):
                        return True
                    steps[nr][nc] = steps[r][c] + 1
                    queue.append((nr, nc))
        return False

    if not can_wait(0):
        return -1
    if can_wait(FOREVER):
        return FOREVER
    low, high = 0, rows * cols
    while high - low > 1:
        middle = (low + high) // 2
        if can_wait(middle):
            low = middle
        else:
            high = middle
    return low
