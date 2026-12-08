import itertools

MOD = 10**9 + 7


def color_the_grid(m, n):
    # A column is legal when no two cells in it match; only legal columns can be painted.
    columns = [c for c in itertools.product(range(3), repeat=m)
               if all(c[i] != c[i + 1] for i in range(m - 1))]
    v = len(columns)
    # Two columns can sit side by side when every row differs between them.
    neighbours = [[a for a in range(v) if all(columns[a][i] != columns[b][i] for i in range(m))]
                  for b in range(v)]
    dp = [1] * v
    for _ in range(n - 1):
        dp = [sum(dp[a] for a in neighbours[b]) % MOD for b in range(v)]
    return sum(dp) % MOD
