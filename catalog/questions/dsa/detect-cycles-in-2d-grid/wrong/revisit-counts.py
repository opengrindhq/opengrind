def contains_cycle(grid: list[list[str]]) -> bool:
    # Wrong on purpose: any neighbour that is already marked counts as a loop, even the cell the walk just left.
    rows, cols = len(grid), len(grid[0])
    seen = [[False] * cols for _ in range(rows)]
    for r in range(rows):
        for c in range(cols):
            if seen[r][c]:
                continue
            seen[r][c] = True
            stack = [(r, c)]
            while stack:
                x, y = stack.pop()
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= nx < rows and 0 <= ny < cols and grid[nx][ny] == grid[x][y]:
                        if seen[nx][ny]:
                            return True
                        seen[nx][ny] = True
                        stack.append((nx, ny))
    return False
