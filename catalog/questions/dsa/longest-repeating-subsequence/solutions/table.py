def longest_repeating_subsequence(text: str) -> int:
    n = len(text)
    # best[i][j]: the answer using the first i letters for one copy and the first j letters for the other.
    # A copy with no letters spells nothing, so row 0 and column 0 stay 0.
    best = [[0] * (n + 1) for _ in range(n + 1)]
    for i in range(1, n + 1):
        a = text[i - 1]
        for j in range(1, n + 1):
            b = text[j - 1]
            diag, up, left = best[i - 1][j - 1], best[i - 1][j], best[i][j - 1]
            gain = 1 if i != j and a == b else 0  # the same letter, at two different indexes
            if gain == 1:
                # Both copies end with this letter.
                best[i][j] = diag + gain
            else:
                # One copy drops its last letter: the first (up) or the second (left).
                best[i][j] = max(up, left)
    return best[n][n]
