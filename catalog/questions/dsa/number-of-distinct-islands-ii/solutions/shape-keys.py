def count_distinct_islands(grid):
    m, n = len(grid), len(grid[0])
    seen = [[False] * n for _ in range(m)]

    def shape_key(cells):
        # The smallest key of the eight copies. Each copy is slid so its smallest row and column are 0.
        best = None
        for swap in (False, True):
            for sx in (1, -1):
                for sy in (1, -1):
                    moved = [((y if swap else x) * sx, (x if swap else y) * sy) for x, y in cells]
                    lo_x = min(p for p, _ in moved)
                    lo_y = min(q for _, q in moved)
                    key = tuple(sorted((p - lo_x, q - lo_y) for p, q in moved))
                    if best is None or key < best:
                        best = key
        return best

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
                name = str(shape_key(cells))  # the key as text, such as "((0, 0), (0, 1))"
                shapes.add(name)
    return len(shapes)
