from collections import deque


def num_enclaves(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    reached = [[False] * n for _ in range(m)]
    queue = deque()
    # Land on the edge can walk off in one step, so all of it is reached at the start.
    for r in range(m):
        for c in range(n):
            on_edge = r in (0, m - 1) or c in (0, n - 1)
            if on_edge and grid[r][c] == 1:
                reached[r][c] = True
                queue.append((r, c))
    while queue:
        y, x = queue.popleft()
        # Land on one of its four sides, not reached yet, can walk off through this cell.
        joined = [
            (ny, nx)
            for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1))
            if 0 <= ny < m and 0 <= nx < n and grid[ny][nx] == 1 and not reached[ny][nx]
        ]
        for ny, nx in joined:
            reached[ny][nx] = True
            queue.append((ny, nx))
    return sum(1 for r in range(m) for c in range(n) if grid[r][c] == 1 and not reached[r][c])
