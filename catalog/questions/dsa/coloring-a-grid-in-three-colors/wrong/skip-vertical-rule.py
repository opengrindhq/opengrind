import itertools

MOD = 10**9 + 7


def color_the_grid(m, n):
    # Wrong on purpose: every column is allowed, so two cells stacked in one column may match.
    columns = list(itertools.product(range(3), repeat=m))
    v = len(columns)
    neighbours = [[a for a in range(v) if all(columns[a][i] != columns[b][i] for i in range(m))]
                  for b in range(v)]
    dp = [1] * v
    for _ in range(n - 1):
        dp = [sum(dp[a] for a in neighbours[b]) % MOD for b in range(v)]
    return sum(dp) % MOD
