def boots_help(n: int, p: int, x: int) -> int:
    # Wrong on purpose: a chance equal to X/100 counts as a win.
    pr = p / 100.0
    qr = (100 - p) / 100.0
    dp = [0.0] * (n + 1)
    dp[0] = 1.0
    for i in range(1, n + 1):
        total = 0.0
        if i >= 2:
            total += dp[i - 2] * pr
        if i >= 3:
            total += dp[i - 3] * qr
        dp[i] = total
    return 1 if dp[n] >= x / 100.0 else 0
