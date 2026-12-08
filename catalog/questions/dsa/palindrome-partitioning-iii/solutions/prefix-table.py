def palindrome_partition(s, k):
    n = len(s)
    # changes[i][j]: letters to change in s[i..j] to make it a palindrome.
    changes = [[0] * n for _ in range(n)]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            inner = changes[i + 1][j - 1] if length > 2 else 0
            changes[i][j] = inner + (s[i] != s[j])
    INF = float("inf")
    # best[i]: fewest changes to cut the first i letters into the current number of pieces.
    best = [INF] + [changes[0][i - 1] for i in range(1, n + 1)]
    for pieces in range(2, k + 1):
        nxt = [INF] * (n + 1)
        for i in range(pieces, n + 1):
            # The last piece is s[t..i-1]; the first t letters form pieces - 1 pieces.
            nxt[i] = min(best[t] + changes[t][i - 1] for t in range(pieces - 1, i))
        best = nxt
    return best[n]
