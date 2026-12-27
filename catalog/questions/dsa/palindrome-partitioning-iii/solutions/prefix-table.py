def palindrome_partition(s, k):
    n = len(s)
    # changes[i][j]: letters to change in s[i..j] to make it a palindrome.
    changes = [[0] * n for _ in range(n)]
    for length in range(2, n + 1):
        for i in range(n - length + 1):
            j = i + length - 1
            inner = changes[i + 1][j - 1] if length > 2 else 0
            ends = 1 if s[i] != s[j] else 0
            changes[i][j] = inner + ends
    INF = float("inf")
    # best[end]: fewest changes to cut the first `end` letters into the current number of pieces.
    best = [INF] + [changes[0][end - 1] for end in range(1, n + 1)]
    for pieces in range(2, k + 1):
        row = [INF] * (n + 1)
        for end in range(pieces, n + 1):
            for start in range(pieces - 1, end):
                # The last piece is s[start..end-1]. The letters before it form one piece fewer.
                before = best[start]
                price = changes[start][end - 1]
                total = before + price
                row[end] = min(row[end], total)
        best = row
    return best[n]
