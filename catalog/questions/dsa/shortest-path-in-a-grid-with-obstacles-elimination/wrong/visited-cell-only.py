from collections import deque


def shortest_path(grid, k):
    m, n = len(grid), len(grid[0])
    # Bug: a cell is marked visited on its first arrival, whatever removals were used to get there.
    seen = {(0, 0)}
    queue = deque([(0, 0, 0, 0)])  # row, column, removals used, steps
    while queue:
        r, c, used, steps = queue.popleft()
        if r == m - 1 and c == n - 1:
            return steps
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n:
                nu = used + grid[nr][nc]
                if nu <= k and (nr, nc) not in seen:
                    seen.add((nr, nc))
                    queue.append((nr, nc, nu, steps + 1))
    return -1
