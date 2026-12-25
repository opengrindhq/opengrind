def longest_repeating_subsequence(text: str) -> int:
    n = len(text)
    best = [[0] * (n + 1) for _ in range(n + 1)]
    for i in range(1, n + 1):
        for j in range(1, n + 1):
            # Wrong on purpose: never checks that the two indexes differ, so each letter matches itself.
            if text[i - 1] == text[j - 1]:
                best[i][j] = best[i - 1][j - 1] + 1
            else:
                best[i][j] = max(best[i - 1][j], best[i][j - 1])
    return best[n][n]
