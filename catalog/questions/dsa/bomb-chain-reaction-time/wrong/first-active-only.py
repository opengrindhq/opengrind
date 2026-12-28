from collections import deque


def detonation_time(grid: list[list[int]]) -> int:
    # Wrong on purpose: only the first active bomb starts the chain; the others wait until it reaches them.
    rows, cols = len(grid), len(grid[0])
    bombs = sum(cell != 0 for row in grid for cell in row)
    active = [(r, c) for r in range(rows) for c in range(cols) if grid[r][c] == 2]
    if not active:
        return 0 if bombs == 0 else -1
    start_r, start_c = active[0]
    seen = [[False] * cols for _ in range(rows)]
    seen[start_r][start_c] = True
    queue = deque([(start_r, start_c, 1)])
    last = 0
    exploded = 0
    while queue:
        r, c, minute = queue.popleft()
        exploded += 1
        last = minute
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and grid[nr][nc] != 0:
                seen[nr][nc] = True
                queue.append((nr, nc, minute + 1))
    return last if exploded == bombs else -1
