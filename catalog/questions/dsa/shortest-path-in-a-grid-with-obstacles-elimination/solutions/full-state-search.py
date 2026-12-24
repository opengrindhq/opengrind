from collections import deque


def shortest_path(grid, k):
    m, n = len(grid), len(grid[0])
    seen = {(0, 0, 0)}
    queue = deque([(0, 0, 0, 0)])  # row, column, removals used, steps
    while queue:
        r, c, used, steps = queue.popleft()
        if r == m - 1 and c == n - 1:
            return steps
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < m and 0 <= nc < n:
                nu = used + grid[nr][nc]
                if nu <= k and (nr, nc, nu) not in seen:
                    seen.add((nr, nc, nu))
                    queue.append((nr, nc, nu, steps + 1))
    return -1
