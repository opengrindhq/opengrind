from collections import deque


def minimum_obstacles(grid: list[list[int]]) -> int:
    # Wrong on purpose: a cell gets its cost the first time it is reached, and is never updated.
    rows, cols = len(grid), len(grid[0])
    cost = [[None] * cols for _ in range(rows)]
    cost[0][0] = 0
    queue = deque([(0, 0)])
    while queue:
        r, c = queue.popleft()
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and cost[nr][nc] is None:
                cost[nr][nc] = cost[r][c] + grid[nr][nc]
                queue.append((nr, nc))
    return cost[rows - 1][cols - 1]
