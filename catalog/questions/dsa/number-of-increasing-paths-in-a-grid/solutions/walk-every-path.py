def count_paths(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    starts = [[0] * n for _ in range(m)]  # paths that start at each cell
    walked = [[0] * n for _ in range(m)]  # times each cell is walked onto
    total = 0
    for si in range(m):
        for sj in range(n):
            # Walk every increasing path that starts here, one cell at a time.
            found = 0
            stack = [(si, sj)]
            while stack:
                i, j = stack.pop()
                found += 1  # one more path, ending on this cell
                walked[i][j] += 1
                for a, b in ((i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1)):
                    if 0 <= a < m and 0 <= b < n and grid[a][b] > grid[i][j]:
                        stack.append((a, b))
            total += found
            starts[si][sj] = found
    return total % (10**9 + 7)
