def shortest_path_binary_matrix(grid: list[list[int]]) -> int:
    # Wrong on purpose: returns the length of the first route the depth-first walk reaches.
    n = len(grid)
    if grid[0][0] == 1 or grid[n - 1][n - 1] == 1:
        return -1
    seen = [[False] * n for _ in range(n)]

    def walk(r: int, c: int, squares: int) -> int:
        if (r, c) == (n - 1, n - 1):
            return squares
        seen[r][c] = True
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                nr, nc = r + dr, c + dc
                if (dr or dc) and 0 <= nr < n and 0 <= nc < n and not seen[nr][nc] and grid[nr][nc] == 0:
                    found = walk(nr, nc, squares + 1)
                    if found != -1:
                        return found
        return -1

    return walk(0, 0, 1)
