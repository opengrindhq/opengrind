from collections import deque


def route_exists(grid: list[list[int]], m: int, n: int) -> bool:
    seen = [[False] * n for _ in range(m)]
    seen[0][0] = True
    queue = deque([(0, 0)])
    while queue:
        i, j = queue.popleft()
        if i == m - 1 and j == n - 1:
            return True
        for ni, nj in ((i + 1, j), (i, j + 1)):
            if ni < m and nj < n and grid[ni][nj] == 1 and not seen[ni][nj]:
                seen[ni][nj] = True
                queue.append((ni, nj))
    return False


def is_possible_to_cut_path(grid: list[list[int]]) -> bool:
    m, n = len(grid), len(grid[0])
    if not route_exists(grid, m, n):
        return True
    for i in range(m):
        for j in range(n):
            if (i, j) in ((0, 0), (m - 1, n - 1)):
                continue
            grid[i][j] ^= 1
            cut = not route_exists(grid, m, n)
            grid[i][j] ^= 1
            if cut:
                return True
    return False
