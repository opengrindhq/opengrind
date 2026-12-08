def max_area_of_island(grid: list[list[int]]) -> int:
    # Wrong on purpose: returns the area of the first island the scan meets, without comparing the others.
    m, n = len(grid), len(grid[0])
    seen = [[False] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 1 and not seen[r][c]:
                seen[r][c] = True
                stack = [(r, c)]
                area = 0
                while stack:
                    y, x = stack.pop()
                    area += 1
                    for ny, nx in ((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)):
                        if 0 <= ny < m and 0 <= nx < n and grid[ny][nx] == 1 and not seen[ny][nx]:
                            seen[ny][nx] = True
                            stack.append((ny, nx))
                return area
    return 0
