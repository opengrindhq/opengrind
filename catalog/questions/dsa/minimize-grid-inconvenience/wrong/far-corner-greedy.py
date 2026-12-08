from collections import deque


def distances(grid: list[list[int]]) -> list[list[int]]:
    n = len(grid)
    dist = [[0 if grid[r][c] == 1 else -1 for c in range(n)] for r in range(n)]
    queue = deque((r, c) for r in range(n) for c in range(n) if grid[r][c] == 1)
    while queue:
        r, c = queue.popleft()
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                nr, nc = r + dr, c + dc
                if 0 <= nr < n and 0 <= nc < n and dist[nr][nc] < 0:
                    dist[nr][nc] = dist[r][c] + 1
                    queue.append((nr, nc))
    return dist


def minimize_inconvenience(grid: list[list[int]]) -> int:
    # Wrong on purpose: convert the empty cell that is currently farthest from every center.
    grid = [row[:] for row in grid]
    n = len(grid)
    dist = distances(grid)
    far = None
    for r in range(n):
        for c in range(n):
            if grid[r][c] == 0 and (far is None or dist[r][c] > dist[far[0]][far[1]]):
                far = (r, c)
    if far is None:
        return max(max(row) for row in dist)
    grid[far[0]][far[1]] = 1
    return max(max(row) for row in distances(grid))
