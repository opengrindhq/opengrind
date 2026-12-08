from collections import deque


def shortest_path_to_food(grid):
    m, n = len(grid), len(grid[0])
    queue = deque()
    seen = [[False] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            if grid[r][c] == "*":
                queue.append((r, c, 0))
                seen[r][c] = True
    while queue:
        r, c, steps = queue.popleft()
        if grid[r][c] == "#":
            return steps
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n and not seen[nr][nc] and grid[nr][nc] != "X":
                seen[nr][nc] = True
                queue.append((nr, nc, steps + 1))
    return -1
