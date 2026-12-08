def min_pieces(s: str, frame: int) -> int:
    n = len(s)
    INF = float('inf')
    dp = [INF] * (n + 1)
    dp[0] = 0
    for i in range(1, n + 1):
        found = False
        for j in range(i - 1, max(0, i - frame) - 1, -1):
            if j <= i - 2 and s[j] == s[j + 1]:
                found = True
            if found and dp[j] + 1 < dp[i]:
                dp[i] = dp[j] + 1
    return -1 if dp[n] == INF else dp[n]
