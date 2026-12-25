from collections import deque


def minimum_obstacles(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    cost = [[float("inf")] * cols for _ in range(rows)]
    cost[0][0] = 0
    queue = deque([(0, 0, 0)])  # walls knocked down so far, row, column
    while queue:
        walls, r, c = queue.popleft()
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                step = grid[nr][nc]
                if walls + step < cost[nr][nc]:
                    cost[nr][nc] = walls + step
                    # Open ground costs nothing, so it goes to the front; a wall costs one, so it waits at the back.
                    if step == 0:
                        queue.appendleft((walls + step, nr, nc))
                    else:
                        queue.append((walls + step, nr, nc))
    return cost[rows - 1][cols - 1]
