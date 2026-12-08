from collections import deque


def oranges_rotting(grid):
    rows, cols = len(grid), len(grid[0])
    grid = [row[:] for row in grid]
    start = next(((r, c) for r in range(rows) for c in range(cols) if grid[r][c] == 2), None)
    if start is None:
        return -1 if any(1 in row for row in grid) else 0
    queue = deque([(start[0], start[1], 0)])
    grid[start[0]][start[1]] = 2
    minutes = 0
    while queue:
        r, c, t = queue.popleft()
        minutes = max(minutes, t)
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 1:
                grid[nr][nc] = 2
                queue.append((nr, nc, t + 1))
    return -1 if any(1 in row for row in grid) else minutes
