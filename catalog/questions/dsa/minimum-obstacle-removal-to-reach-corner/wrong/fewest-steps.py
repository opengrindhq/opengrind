from collections import deque


def minimum_obstacles(grid: list[list[int]]) -> int:
    # Wrong on purpose: find a route with the fewest steps, then count the walls on that route.
    rows, cols = len(grid), len(grid[0])
    walls = [[None] * cols for _ in range(rows)]
    walls[0][0] = 0
    queue = deque([(0, 0)])
    while queue:
        r, c = queue.popleft()
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and walls[nr][nc] is None:
                walls[nr][nc] = walls[r][c] + grid[nr][nc]
                queue.append((nr, nc))
    return walls[rows - 1][cols - 1]
