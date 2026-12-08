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
            from_left = row[j - 1] if j > 0 else 0
            if j == n - 1:
                # A path stops at the right edge, so it is counted here and never carried up.
                answer = (answer + start + from_left) % MOD
            else:
                row[j] = (start + below[j] + from_left) % MOD
        below = row
    return answer
