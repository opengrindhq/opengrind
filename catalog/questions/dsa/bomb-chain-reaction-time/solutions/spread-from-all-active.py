from collections import deque


def detonation_time(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    seen = [[False] * cols for _ in range(rows)]
    queue = deque()
    bombs = 0
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] != 0:
                bombs += 1
            if grid[r][c] == 2:
                seen[r][c] = True
                queue.append((r, c, 1))
    if bombs == 0:
        return 0
    last = 0
    exploded = 0
    while queue:
        r, c, minute = queue.popleft()
        exploded += 1
        last = minute
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and not seen[nr][nc] and grid[nr][nc] == 1:
                seen[nr][nc] = True
                queue.append((nr, nc, minute + 1))
    return last if exploded == bombs else -1
