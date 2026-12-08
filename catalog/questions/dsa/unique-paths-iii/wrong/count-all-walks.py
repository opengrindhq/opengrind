def count_walks(grid: list[list[int]]) -> int:
    # Wrong on purpose: counts every walk to the finish, whether or not it covers the walkable cells.
    rows, cols = len(grid), len(grid[0])
    start = finish = (0, 0)
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 1:
                start = (r, c)
            elif grid[r][c] == 2:
                finish = (r, c)
    used = [[False] * cols for _ in range(rows)]

    def walk(r: int, c: int) -> int:
        if (r, c) == finish:
            return 1
        total = 0
        used[r][c] = True
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != -1 and not used[nr][nc]:
                total += walk(nr, nc)
        used[r][c] = False
        return total

    return walk(start[0], start[1])
