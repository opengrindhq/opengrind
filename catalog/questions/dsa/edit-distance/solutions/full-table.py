def min_distance(word1: str, word2: str) -> int:
    n, m = len(word1), len(word2)
    # dp[i][j]: the fewest changes that turn the first i letters of word1 into the first j of word2.
    dp = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(n + 1):
        dp[i][0] = i
    for j in range(m + 1):
        dp[0][j] = j
    for i in range(1, n + 1):
        a = word1[i - 1]
        for j in range(1, m + 1):
            b = word2[j - 1]
            above, left, corner = dp[i - 1][j], dp[i][j - 1], dp[i - 1][j - 1]
            if a == b:
                dp[i][j] = corner
            else:
                # One change: remove a (above), add b (left) or swap a for b (corner).
                dp[i][j] = 1 + min(above, left, corner)
    return dp[n][m]
