def count_distinct_islands(grid):
    n, m = len(grid), len(grid[0])
    seen = [[False] * m for _ in range(n)]
    shapes = set()
    for i in range(n):
        for j in range(m):
            if grid[i][j] == 1 and not seen[i][j]:
                shape = []
                stack = [(i, j)]
                seen[i][j] = True
                while stack:
                    r, c = stack.pop()
                    shape.append((r - i, c - j))
                    for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                        if 0 <= nr < n and 0 <= nc < m and grid[nr][nc] == 1 and not seen[nr][nc]:
                            seen[nr][nc] = True
                            stack.append((nr, nc))
                shapes.add(tuple(sorted(shape)))
    return len(shapes)
