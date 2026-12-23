def longest_palindrome_subseq(s: str) -> int:
    n = len(s)
    # dp[i][j]: the longest palindrome in the piece from s[i] to s[j]. An empty piece, j before i, stays 0.
    dp = [[0] * n for _ in range(n)]
    for i in range(n - 1, -1, -1):
        first = s[i]
        dp[i][i] = 1
        for j in range(i + 1, n):
            last = s[j]
            inside, below, left = dp[i + 1][j - 1], dp[i + 1][j], dp[i][j - 1]
            if first == last:
                # Keep both ends around the best of the piece inside them.
                dp[i][j] = inside + 2
            else:
                # Both ends can't stay: drop the first (below) or the last (left).
                dp[i][j] = max(below, left)
    return dp[0][n - 1]
