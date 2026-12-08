def shortest_path_binary_matrix(grid: list[list[int]]) -> int:
    n = len(grid)
    if grid[0][0] == 1 or grid[n - 1][n - 1] == 1:
        return -1
    best = -1
    used = [[False] * n for _ in range(n)]

    def walk(r: int, c: int, squares: int) -> None:
        nonlocal best
        if (r, c) == (n - 1, n - 1):
            if best == -1 or squares < best:
                best = squares
            return
        used[r][c] = True
        for dr in (-1, 0, 1):
            for dc in (-1, 0, 1):
                nr, nc = r + dr, c + dc
                if (dr or dc) and 0 <= nr < n and 0 <= nc < n and not used[nr][nc] and grid[nr][nc] == 0:
                    walk(nr, nc, squares + 1)
        used[r][c] = False

    walk(0, 0, 1)
    return best
