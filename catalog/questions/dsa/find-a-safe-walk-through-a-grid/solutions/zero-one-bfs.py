from collections import deque


def find_safe_walk(grid: list[list[int]], health: int) -> bool:
    m, n = len(grid), len(grid[0])
    best = [[float("inf")] * n for _ in range(m)]
    best[0][0] = grid[0][0]
    queue = deque([(grid[0][0], 0, 0)])  # damage so far, row, column
    while queue:
        damage, i, j = queue.popleft()
        for a, b in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
            if 0 <= a < m and 0 <= b < n:
                cost = damage + grid[a][b]
                if cost < best[a][b]:
                    best[a][b] = cost
                    # A safe cell costs nothing, so it goes to the front; an unsafe one goes to the back.
                    if grid[a][b] == 0:
                        queue.appendleft((cost, a, b))
                    else:
                        queue.append((cost, a, b))
    return best[m - 1][n - 1] < health
