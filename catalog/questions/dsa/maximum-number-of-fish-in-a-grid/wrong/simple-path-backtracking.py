def find_max_fish(grid: list[list[int]]) -> int:
    m = len(grid)
    n = len(grid[0])
    visited = [[False] * n for _ in range(m)]

    def dfs(r: int, c: int) -> int:
        visited[r][c] = True
        best_child = 0
        for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n and grid[nr][nc] > 0 and not visited[nr][nc]:
                best_child = max(best_child, dfs(nr, nc))
        visited[r][c] = False
        return grid[r][c] + best_child

    best = 0
    for r in range(m):
        for c in range(n):
            if grid[r][c] > 0:
                best = max(best, dfs(r, c))
    return best
