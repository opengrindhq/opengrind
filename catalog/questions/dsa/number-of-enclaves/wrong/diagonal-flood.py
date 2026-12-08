from collections import deque


def num_enclaves(grid: list[list[int]]) -> int:
    # Wrong on purpose: the flood also steps diagonally, so land touching the edge at a corner counts as reached.
    m, n = len(grid), len(grid[0])
    reached = [[False] * n for _ in range(m)]
    queue = deque()
    for i in range(m):
        for j in range(n):
            if (i in (0, m - 1) or j in (0, n - 1)) and grid[i][j] == 1:
                reached[i][j] = True
                queue.append((i, j))
    while queue:
        i, j = queue.popleft()
        for di in (-1, 0, 1):
            for dj in (-1, 0, 1):
                a, b = i + di, j + dj
                if (di or dj) and 0 <= a < m and 0 <= b < n and grid[a][b] == 1 and not reached[a][b]:
                    reached[a][b] = True
                    queue.append((a, b))
    return sum(1 for i in range(m) for j in range(n) if grid[i][j] == 1 and not reached[i][j])
