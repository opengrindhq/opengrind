from collections import deque


def oranges_rotting(grid):
    rows, cols = len(grid), len(grid[0])
    tray = [row[:] for row in grid]
    queue = deque()
    fresh = 0
    for r in range(rows):
        for c in range(cols):
            if tray[r][c] == 2:
                queue.append((r, c, 0))
            elif tray[r][c] == 1:
                fresh += 1
    minutes = 0
    while queue:
        r, c, t = queue.popleft()
        minutes = max(minutes, t)
        nt = t + 1
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and tray[nr][nc] == 1:
                # Marked when queued, so each orange is queued once, with the earliest minute it can rot.
                tray[nr][nc] = 2
                fresh -= 1
                queue.append((nr, nc, nt))
    return minutes if fresh == 0 else -1
