def count_distinct_islands(grid):
    # Wrong on purpose: an island is named by the smallest key of its four turns, and it is never flipped.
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
                best = None
                for _ in range(4):
                    cells = [(y, -x) for x, y in cells]
                    lo_x = min(p for p, _ in cells)
                    lo_y = min(q for _, q in cells)
                    key = tuple(sorted((p - lo_x, q - lo_y) for p, q in cells))
                    if best is None or key < best:
                        best = key
                name = str(best)
                shapes.add(name)
    return len(shapes)
