def count_paths(grid: list[str]) -> int:
    # Wrong on purpose: writes over one list of counts, and skips a blocked cell without setting its count to zero.
    n = len(grid)
    MOD = 1000000007
    row = [0] * n
    answer = 0
    for i in range(n - 1, -1, -1):
        for j in range(n):
            if grid[i][j] == '#':
                continue
            start = 1 if i == n - 1 else 0
            from_below = row[j]
            from_left = row[j - 1] if j > 0 else 0
            paths = (start + from_below + from_left) % MOD
            if j == n - 1:
                answer = (answer + paths) % MOD
            else:
                row[j] = paths
    return answer
