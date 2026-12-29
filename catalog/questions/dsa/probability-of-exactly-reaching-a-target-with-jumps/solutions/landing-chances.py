def boots_help(n: int, p: int, x: int) -> int:
    pr = p / 100.0
    qr = (100 - p) / 100.0
    limit = x / 100.0
    dp = [0.0] * (n + 1)  # dp[i]: the chance of ever landing on i
    dp[0] = 1.0
    for i in range(1, n + 1):
        by_two = 0.0
        by_three = 0.0
        if i >= 2:
            two_back = dp[i - 2]
            by_two = two_back * pr  # the last jump was a 2
        if i >= 3:
            three_back = dp[i - 3]
            by_three = three_back * qr  # the last jump was a 3
        chance = by_two + by_three
        dp[i] = chance
    return 1 if dp[n] > limit else 0
