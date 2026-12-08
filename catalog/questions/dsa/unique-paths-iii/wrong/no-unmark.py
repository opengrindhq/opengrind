def count_walks(grid: list[list[int]]) -> int:
    # Wrong on purpose: a cell stays marked after the walk leaves it.
    rows, cols = len(grid), len(grid[0])
    walkable = sum(1 for row in grid for cell in row if cell != -1)
    start = finish = (0, 0)
    for r in range(rows):
        for c in range(cols):
            if grid[r][c] == 1:
                start = (r, c)
            elif grid[r][c] == 2:
                finish = (r, c)
    used = [[False] * cols for _ in range(rows)]

    def walk(r: int, c: int, visited: int) -> int:
        if (r, c) == finish:
            return 1 if visited == walkable else 0
        total = 0
        used[r][c] = True
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != -1 and not used[nr][nc]:
                total += walk(nr, nc, visited + 1)
        return total

    return walk(start[0], start[1], 1)
