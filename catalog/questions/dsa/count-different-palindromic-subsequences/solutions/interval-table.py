def count_palindromic_subsequences(s: str) -> int:
    MOD = 10**9 + 7
    n = len(s)
    codes = [ord(ch) - ord("a") for ch in s]
    # first[k][i]: first position at or after i holding letter k (n if none).
    # last[k][j]: last position at or before j holding letter k (-1 if none).
    first = [[n] * (n + 1) for _ in range(4)]
    last = [[-1] * n for _ in range(4)]
    for k in range(4):
        for i in range(n - 1, -1, -1):
            first[k][i] = i if codes[i] == k else first[k][i + 1]
        for j in range(n):
            last[k][j] = j if codes[j] == k else (last[k][j - 1] if j else -1)
    # dp[i][j]: different palindromes inside s[i..j]; stays 0 when i > j.
    dp = [[0] * (n + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(i, n):
            total = 0
            for k in range(4):
                lo = first[k][i]
                if lo > j:
                    continue
                # The single letter, then the wrapped palindromes using its outermost pair.
                total += 1
                hi = last[k][j]
                if lo < hi:
                    total += 1 + dp[lo + 1][hi - 1]
            dp[i][j] = total % MOD
    return dp[0][n - 1]
