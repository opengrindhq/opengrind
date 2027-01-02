from collections import deque


def find_safe_walk(grid: list[list[int]], health: int) -> bool:
    # Wrong on purpose: a cell gets its damage the first time it is reached, and is never updated.
    m, n = len(grid), len(grid[0])
    best = [[float("inf")] * n for _ in range(m)]
    best[0][0] = grid[0][0]
    queue = deque([(grid[0][0], 0, 0)])  # damage so far, row, column
    while queue:
        damage, i, j = queue.popleft()
        for a, b in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
            if 0 <= a < m and 0 <= b < n and best[a][b] == float("inf"):
                best[a][b] = damage + grid[a][b]
                queue.append((best[a][b], a, b))
    return best[m - 1][n - 1] < health
