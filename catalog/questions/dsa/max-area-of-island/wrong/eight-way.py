def max_area_of_island(grid: list[list[int]]) -> int:
    # Wrong on purpose: joins cells that touch diagonally as well as side by side.
    m, n = len(grid), len(grid[0])
    seen = [[False] * n for _ in range(m)]
    best = 0
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 1 and not seen[r][c]:
                seen[r][c] = True
                stack = [(r, c)]
                area = 0
                while stack:
                    y, x = stack.pop()
                    area += 1
                    for dy in (-1, 0, 1):
                        for dx in (-1, 0, 1):
                            ny, nx = y + dy, x + dx
                            if 0 <= ny < m and 0 <= nx < n and grid[ny][nx] == 1 and not seen[ny][nx]:
                                seen[ny][nx] = True
                                stack.append((ny, nx))
                best = max(best, area)
    return best
