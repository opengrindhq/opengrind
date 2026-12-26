def count_distinct_islands(grid):
    # Wrong on purpose: an island is named by its cells as they stand, slid to the top-left but never turned or flipped.
    m, n = len(grid), len(grid[0])
    seen = [[False] * n for _ in range(m)]
    shapes = set()
    for si in range(m):
        for sj in range(n):
            if grid[si][sj] == 1 and not seen[si][sj]:
                seen[si][sj] = True
                stack = [(si, sj)]
                cells = []
                while stack:
                    i, j = stack.pop()
                    cells.append((i, j))
                    for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        ni, nj = i + di, j + dj
                        if 0 <= ni < m and 0 <= nj < n and grid[ni][nj] == 1 and not seen[ni][nj]:
                            seen[ni][nj] = True
                            stack.append((ni, nj))
                lo_x = min(x for x, _ in cells)
                lo_y = min(y for _, y in cells)
                name = str(tuple(sorted((x - lo_x, y - lo_y) for x, y in cells)))
                shapes.add(name)
    return len(shapes)
