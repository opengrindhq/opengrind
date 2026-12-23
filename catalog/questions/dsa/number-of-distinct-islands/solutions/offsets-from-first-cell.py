def count_distinct_islands(grid):
    n, m = len(grid), len(grid[0])
    seen = [[False] * m for _ in range(n)]
    shapes = set()
    for i in range(n):
        for j in range(m):
            if grid[i][j] == 1 and not seen[i][j]:
                # (i, j) is the first cell of a new island: the one every offset is measured from.
                shape = []
                stack = [(i, j)]
                seen[i][j] = True
                while stack:
                    r, c = stack.pop()
                    down, right = r - i, c - j  # right is negative for a cell to the left
                    shape.append((down, right))
                    for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                        if 0 <= nr < n and 0 <= nc < m and grid[nr][nc] == 1 and not seen[nr][nc]:
                            seen[nr][nc] = True
                            stack.append((nr, nc))
                shape.sort()
                key = str(shape)  # the offsets as text, such as "[(0, 0), (0, 1)]"
                is_new = key not in shapes
                if is_new:
                    shapes.add(key)
    return len(shapes)
