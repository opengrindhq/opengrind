def minimum_changes(s: str, k: int) -> int:
    n = len(s)
    INF = float("inf")

    def changes_for(piece, d):
        # Written in rows of d letters, each group is a column. Letter i sits in row i // d, and its partner is
        # in the same column of the mirror row. Count the pairs that differ.
        rows = len(piece) // d
        return sum(piece[i] != piece[(rows - 1 - i // d) * d + i % d] for i in range(rows // 2 * d))

    def piece_price(piece):
        # Fewest changes that make this piece a semi-palindrome. One letter has no d to try, so it stays at INF.
        length = len(piece)
        return min((changes_for(piece, d) for d in range(1, length) if length % d == 0), default=INF)

    # prices[i][j]: fewest changes that make the piece s[i..j] a semi-palindrome.
    prices = [[INF] * n for _ in range(n)]
    for i in range(n):
        for j in range(i + 1, n):
            prices[i][j] = piece_price(s[i:j + 1])
    # best[end]: fewest changes to cut the first `end` letters into the current number of pieces.
    best = [INF] + [prices[0][end - 1] for end in range(1, n + 1)]
    for pieces in range(2, k + 1):
        row = [INF] * (n + 1)
        for end in range(2 * pieces, n + 1):
            for start in range(2 * (pieces - 1), end - 1):
                # The last piece is s[start..end-1]. The letters before it form one piece fewer.
                before = best[start]
                price = prices[start][end - 1]
                total = before + price
                row[end] = min(row[end], total)
        best = row
    return best[n]
