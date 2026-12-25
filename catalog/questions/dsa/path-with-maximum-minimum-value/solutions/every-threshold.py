def maximum_minimum_path(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    values = sorted({v for row in grid for v in row}, reverse=True)
    for score in values:
        if grid[0][0] < score:
            continue
        reached = {(0, 0)}
        todo = [(0, 0)]
        while todo:
            i, j = todo.pop()
            if (i, j) == (m - 1, n - 1):
                return score
            for x, y in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
                if 0 <= x < m and 0 <= y < n and (x, y) not in reached and grid[x][y] >= score:
                    reached.add((x, y))
                    todo.append((x, y))
    return -1
