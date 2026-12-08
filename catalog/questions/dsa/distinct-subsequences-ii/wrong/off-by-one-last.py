def distinct_subsequences(s: str) -> int:
    MOD = 10**9 + 7
    # dp[i] counts the distinct subsequences of the first i letters, the empty one included.
    dp = [1] * (len(s) + 1)
    last = {}
    for i, ch in enumerate(s):
        dp[i + 1] = 2 * dp[i] % MOD
        if ch in last:
            dp[i + 1] = (dp[i + 1] - dp[last[ch] + 1]) % MOD
        last[ch] = i
    return (dp[len(s)] - 1) % MOD
