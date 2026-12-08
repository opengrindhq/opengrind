from collections import deque


def minimum_obstacles(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    cost = [[float("inf")] * cols for _ in range(rows)]
    cost[0][0] = 0
    queue = deque([(0, 0)])
    while queue:
        r, c = queue.popleft()
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols:
                step = grid[nr][nc]
                if cost[r][c] + step < cost[nr][nc]:
                    cost[nr][nc] = cost[r][c] + step
                    # Open ground costs nothing, so it goes to the front; a wall costs one, so it waits at the back.
                    if step == 0:
                        queue.appendleft((nr, nc))
                    else:
                        queue.append((nr, nc))
    return cost[rows - 1][cols - 1]
