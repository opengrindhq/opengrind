from collections import deque


def shortest_path_to_food(grid):
    m, n = len(grid), len(grid[0])
    dist = [[-1] * n for _ in range(m)]
    queue = deque()
    for r in range(m):
        for c in range(n):
            if grid[r][c] == "*":
                dist[r][c] = 0
                queue.append((r, c))
    while queue:
        r, c = queue.popleft()
        steps = dist[r][c]
        if grid[r][c] == "#":
            return steps
        next_steps = steps + 1
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n and dist[nr][nc] == -1 and grid[nr][nc] != "X":
                dist[nr][nc] = next_steps
                queue.append((nr, nc))
    return -1
