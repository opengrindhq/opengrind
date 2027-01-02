def longest_palindromic_subsequence(s: str, k: int) -> int:
    n = len(s)
    # best[i][j][c]: the longest palindromic subsequence of s[i..j] that costs at most c operations.
    best = [[None] * n for _ in range(n)]
    for p in range(n):
        best[p][p] = [1] * (k + 1)
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            first, last = s[i], s[j]
            gap = abs(ord(first) - ord(last))
            # The shorter way around the alphabet, since it wraps from a to z.
            cost = min(gap, 26 - gap)
            # Drop the first letter or the last letter.
            without_first, without_last = best[i + 1][j], best[i][j - 1]
            row = [max(a, b) for a, b in zip(without_first, without_last)]
            if cost <= k:
                # Keep both ends as a matched pair, paying its cost, and add the best palindrome inside.
                inside = best[i + 1][j - 1] if length > 2 else [0] * (k + 1)
                row[cost:] = [max(x, y + 2) for x, y in zip(row[cost:], inside)]
            best[i][j] = row
    return best[0][n - 1][k]
