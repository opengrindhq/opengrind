def minimum_changes(s: str, k: int) -> int:
    n = len(s)
    INF = float("inf")

    def changes_for(piece, d):
        # Written in rows of d letters, each group is a column. Compare every row with its mirror row.
        rows = len(piece) // d
        changes = 0
        for group in range(d):
            for top in range(rows // 2):
                bottom = rows - 1 - top
                i, j = top * d + group, bottom * d + group
                upper, lower = piece[i], piece[j]
                differ = 1 if upper != lower else 0
                changes += differ
        return changes

    def piece_price(piece):
        # Fewest changes that make this piece a semi-palindrome. One letter has no d to try, so it stays at INF.
        price = INF
        for d in range(1, len(piece)):
            if len(piece) % d == 0:
                price = min(price, changes_for(piece, d))
        return price

    def fewest(start, pieces):
        # Fewest changes to cut s[start:] into this many pieces, trying every place to end the first one.
        if pieces <= 1:
            return piece_price(s[start:])
        best = INF
        # Every piece takes two letters or more, so leave two for each piece still to come.
        for end in range(start + 2, n - 2 * (pieces - 1) + 1):
            piece = s[start:end]
            price = piece_price(piece)
            rest = fewest(end, pieces - 1)
            total = price + rest
            best = min(best, total)
        return best

    return fewest(0, k)
