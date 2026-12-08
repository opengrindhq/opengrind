def max_delete_operations(s):
    n = len(s)
    dp = [0] * (n + 1)
    prev = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        ch = s[i]
        seg = [p + 1 if c == ch else 0 for c, p in zip(s[i + 1:], prev[i + 2:])]
        cur = [0] * (i + 1) + seg + [0]
        half = (n - i) // 2
        dp[i] = 1 + max([dp[i + L] for L in range(1, half + 1) if cur[i + L] >= L], default=0)
        prev = cur
    return dp[0]
