def count_paths(grid: list[list[int]], k: int) -> int:
    # Wrong on purpose: counts the paths whose total is at most k, not exactly k.
    MOD = 1_000_000_007
    n, m = len(grid), len(grid[0])
    prev = [[0] * (k + 1) for _ in range(m)]
    for i in range(n):
        cur = [[0] * (k + 1) for _ in range(m)]
        for j in range(m):
            c = grid[i][j]
            if c > k:
                continue
            if i == 0 and j == 0:
                cur[j][c] = 1
                continue
            sources = []
            if i > 0:
                sources.append(prev[j])
            if j > 0:
                sources.append(cur[j - 1])
            for src in sources:
                cur[j][c:] = [(x + y) % MOD for x, y in zip(cur[j][c:], src)]
        prev = cur
    return sum(prev[m - 1]) % MOD
