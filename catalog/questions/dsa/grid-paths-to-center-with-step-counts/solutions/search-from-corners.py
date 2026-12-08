def count_center_paths(grid: list[list[int]]) -> int:
    n = len(grid)
    mid = n // 2
    on_path = [[False] * n for _ in range(n)]

    def ways(r: int, c: int) -> int:
        if r == mid and c == mid:
            return 1
        on_path[r][c] = True
        total = 0
        power = grid[r][c]
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr * power, c + dc * power
            if 0 <= nr < n and 0 <= nc < n and not on_path[nr][nc]:
                total += ways(nr, nc)
        on_path[r][c] = False
        return total

    corners = [(0, 0), (0, n - 1), (n - 1, 0), (n - 1, n - 1)]
    return sum(ways(r, c) for r, c in corners)
