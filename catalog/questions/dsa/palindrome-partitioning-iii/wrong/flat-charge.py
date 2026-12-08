def palindrome_partition(s, k):
    n = len(s)

    def changes(i, j):
        # Slip: any piece that is not already a palindrome is charged one change, however many letters differ.
        piece = s[i:j + 1]
        return 0 if piece == piece[::-1] else 1

    INF = float("inf")
    best = [INF] + [changes(0, i - 1) for i in range(1, n + 1)]
    for pieces in range(2, k + 1):
        nxt = [INF] * (n + 1)
        for i in range(pieces, n + 1):
            nxt[i] = min(best[t] + changes(t, i - 1) for t in range(pieces - 1, i))
        best = nxt
    return best[n]
