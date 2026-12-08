def longest_palindromic_subsequence(s: str, k: int) -> int:
    # Wrong on purpose: the cost is the straight distance, so a and z look 25 operations apart.
    n = len(s)
    best = [[None] * n for _ in range(n)]
    for length in range(1, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            if i == j:
                best[i][j] = [1] * (k + 1)
                continue
            cost = abs(ord(s[i]) - ord(s[j]))
            row = [max(a, b) for a, b in zip(best[i + 1][j], best[i][j - 1])]
            if cost <= k:
                inner = best[i + 1][j - 1] if j > i + 1 else [0] * (k + 1)
                row[cost:] = [max(x, y + 2) for x, y in zip(row[cost:], inner)]
            best[i][j] = row
    return best[0][n - 1][k]
