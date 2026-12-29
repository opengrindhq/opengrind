def count_paths(grid: list[str]) -> int:
    n = len(grid)
    MOD = 1000000007
    below = [0] * n
    answer = 0
    for i in range(n - 1, -1, -1):
        row = [0] * n
        for j in range(n):
            if grid[i][j] == '#':
                continue
            start = 1 if i == n - 1 else 0
            from_below = below[j]
            from_left = row[j - 1] if j > 0 else 0
            paths = (start + from_below + from_left) % MOD
            if j == n - 1:
                # Paths stop here: add them to the answer, and leave row[j] at 0 so none climb on.
                answer = (answer + paths) % MOD
            else:
                row[j] = paths
        below = row
    return answer
