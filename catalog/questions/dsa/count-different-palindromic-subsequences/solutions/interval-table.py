MOD = 10**9 + 7


def count_palindromic_subsequences(s: str) -> int:
    n = len(s)
    # first[k][i]: first position at or after i holding letter k (n if none).
    # last[k][j]: last position at or before j holding letter k (-1 if none).
    first = [[n] * (n + 1) for _ in range(4)]
    last = [[-1] * n for _ in range(4)]
    for k, ch in enumerate("abcd"):
        for i in range(n - 1, -1, -1):
            first[k][i] = i if s[i] == ch else first[k][i + 1]
        for j in range(n):
            last[k][j] = j if s[j] == ch else (last[k][j - 1] if j else -1)
    # dp[i][j]: different palindromes inside s[i..j]; stays 0 when i > j.
    dp = [[0] * (n + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(i, n):
            # Three kinds of palindrome: one letter alone, an equal pair, and a pair wrapped around a shorter palindrome.
            alone, pairs, wrapped = 0, 0, 0
            for k in range(4):
                lo = first[k][i]
                if lo <= j:
                    alone += 1
                    # Only the first and last of this letter: a pair inside them makes nothing new.
                    hi = last[k][j]
                    if lo < hi:
                        pairs += 1
                        wrapped += dp[lo + 1][hi - 1]
            dp[i][j] = (alone + pairs + wrapped) % MOD
    return dp[0][n - 1]
