from collections import deque


def minimum_obstacles(grid: list[list[int]]) -> int:
    # Wrong on purpose: a cell gets its cost the first time it is reached, and is never updated.
    rows, cols = len(grid), len(grid[0])
    cost = [[float("inf")] * cols for _ in range(rows)]
    cost[0][0] = 0
    queue = deque([(0, 0, 0)])  # walls knocked down so far, row, column
    while queue:
        walls, r, c = queue.popleft()
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and cost[nr][nc] == float("inf"):
                cost[nr][nc] = walls + grid[nr][nc]
                queue.append((cost[nr][nc], nr, nc))
    return cost[rows - 1][cols - 1]
