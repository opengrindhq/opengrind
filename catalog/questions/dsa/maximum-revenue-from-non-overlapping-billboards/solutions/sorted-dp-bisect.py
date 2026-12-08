from bisect import bisect_right


def max_revenue(m, billboards, revenue, x):
    order = sorted(range(len(billboards)), key=lambda i: billboards[i])
    pos = [billboards[i] for i in order]
    rev = [revenue[i] for i in order]
    n = len(pos)
    dp = [0] * (n + 1)  # dp[k] = best total using only the first k sites
    for i in range(n):
        # k counts the sites at or before pos[i] - x; all of them are compatible with site i
        k = bisect_right(pos, pos[i] - x)
        dp[i + 1] = max(dp[i], rev[i] + dp[k])
    return dp[n]
