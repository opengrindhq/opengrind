def count_paths(grid: list[list[int]], k: int) -> int:
    MOD = 1_000_000_007
    n, m = len(grid), len(grid[0])

    def walk(i, j, total):
        # Paths from (i, j) to the end that finish on k. total already holds this cell's coins.
        if total > k:
            return 0  # coins are never negative, so the total can't come back down
        if i == n - 1 and j == m - 1:
            hit = 1 if total == k else 0
            return hit
        ways = 0
        for r, c in ((i, j + 1), (i + 1, j)):
            if r < n and c < m:
                coins = grid[r][c]
                ways += walk(r, c, total + coins)
        return ways % MOD

    answer = walk(0, 0, grid[0][0])
    return answer
