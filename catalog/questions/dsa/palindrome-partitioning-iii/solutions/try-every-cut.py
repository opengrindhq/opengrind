def palindrome_partition(s, k):
    n = len(s)

    def changes(piece):
        # Letters to change to make this piece a palindrome: one for each mirror pair that differs.
        count = 0
        i, j = 0, len(piece) - 1
        while i < j:
            if piece[i] != piece[j]:
                count += 1
            i += 1
            j -= 1
        return count

    def fewest(start, pieces):
        # Fewest changes to cut s[start:] into this many pieces, trying every place to end the first one.
        if pieces == 1:
            return changes(s[start:])
        best = float("inf")
        for end in range(start + 1, n - pieces + 2):
            piece = s[start:end]
            price = changes(piece)
            rest = fewest(end, pieces - 1)
            total = price + rest
            best = min(best, total)
        return best

    return fewest(0, k)
