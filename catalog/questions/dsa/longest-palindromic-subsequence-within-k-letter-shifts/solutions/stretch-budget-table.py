def longest_palindromic_subsequence(s: str, k: int) -> int:
    n = len(s)
    # best[i][j][c]: the longest palindromic subsequence of s[i..j] that costs at most c operations.
    best = [[None] * n for _ in range(n)]
    for length in range(1, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            if i == j:
                best[i][j] = [1] * (k + 1)
                continue
            gap = abs(ord(s[i]) - ord(s[j]))
            # The shorter way around the alphabet, since it wraps from a to z.
            cost = min(gap, 26 - gap)
            # Drop the first letter or the last letter.
            row = [max(a, b) for a, b in zip(best[i + 1][j], best[i][j - 1])]
            if cost <= k:
                # Keep both ends as a matched pair, paying its cost, and add the best palindrome inside.
                inner = best[i + 1][j - 1] if j > i + 1 else [0] * (k + 1)
                row[cost:] = [max(x, y + 2) for x, y in zip(row[cost:], inner)]
            best[i][j] = row
    return best[0][n - 1][k]
