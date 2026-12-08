from collections import deque


def shortest_path(grid, k):
    m, n = len(grid), len(grid[0])
    # A shortest route has m + n - 2 steps, so it passes at most m + n - 3 cells between the corners.
    limit = max(0, min(k, m + n - 3))
    width = limit + 1
    seen = bytearray(m * n * width)
    seen[0] = 1
    queue = deque([(0, 0, 0, 0)])  # row, column, removals used, steps
    while queue:
        r, c, used, steps = queue.popleft()
        if r == m - 1 and c == n - 1:
            return steps
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n:
                nu = used + grid[nr][nc]
                if nu <= limit:
                    key = (nr * n + nc) * width + nu
                    if not seen[key]:
                        seen[key] = 1
                        queue.append((nr, nc, nu, steps + 1))
    return -1
