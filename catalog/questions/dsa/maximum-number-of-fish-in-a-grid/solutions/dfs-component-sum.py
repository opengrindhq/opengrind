def find_max_fish(grid: list[list[int]]) -> int:
    m = len(grid)
    n = len(grid[0])
    visited = [[False] * n for _ in range(m)]

    def dfs(r: int, c: int) -> int:
        if r < 0 or r >= m or c < 0 or c >= n or grid[r][c] == 0 or visited[r][c]:
            return 0
        visited[r][c] = True
        total = grid[r][c]
        for way, dr, dc in (("up", -1, 0), ("down", 1, 0), ("left", 0, -1), ("right", 0, 1)):
            total += dfs(r + dr, c + dc)
        return total

    best = 0
    for r in range(m):
        for c in range(n):
            if grid[r][c] > 0 and not visited[r][c]:
                best = max(best, dfs(r, c))
    return best
