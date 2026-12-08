from collections import deque


def shortest_path_binary_matrix(grid: list[list[int]]) -> int:
    # Wrong on purpose: diagonal moves are left out.
    n = len(grid)
    if grid[0][0] == 1 or grid[n - 1][n - 1] == 1:
        return -1
    seen = [[False] * n for _ in range(n)]
    seen[0][0] = True
    queue = deque([(0, 0, 1)])
    while queue:
        r, c, squares = queue.popleft()
        if (r, c) == (n - 1, n - 1):
            return squares
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < n and 0 <= nc < n and not seen[nr][nc] and grid[nr][nc] == 0:
                seen[nr][nc] = True
                queue.append((nr, nc, squares + 1))
    return -1
