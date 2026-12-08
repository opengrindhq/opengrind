def count_permutations(n: int) -> int:
    MOD = 1_000_000_007
    dp = [0] * (n + 1)
    dp[0] = 1
    for i in range(1, n + 1):
        total = dp[i - 1]
        if i >= 2:
            total += (i - 1) * dp[i - 2]
        if i >= 3:
            total += (i - 1) * (i - 2) * dp[i - 3]
        dp[i] = total % MOD
    return dp[n]
