def max_product(s: str) -> int:
    # Wrong on purpose: cut the string once, then take the longest palindrome on each side.
    def longest(part: str) -> int:
        n = len(part)
        dp = [[0] * n for _ in range(n)]
        for i in range(n - 1, -1, -1):
            dp[i][i] = 1
            for j in range(i + 1, n):
                if part[i] == part[j]:
                    dp[i][j] = dp[i + 1][j - 1] + 2
                else:
                    dp[i][j] = max(dp[i + 1][j], dp[i][j - 1])
        return dp[0][n - 1]

    return max(longest(s[:cut]) * longest(s[cut:]) for cut in range(1, len(s)))
