def count_paths(grid: list[str]) -> int:
    # Wrong on purpose: keeps climbing the rightmost column, so every cell there counts as an end.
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
            row[j] = (start + below[j] + from_left) % MOD
            if j == n - 1:
                answer = (answer + row[j]) % MOD
        below = row
    return answer
