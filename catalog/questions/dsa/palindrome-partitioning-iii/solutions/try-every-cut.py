def palindrome_partition(s, k):
    n = len(s)

    def changes(i, j):
        count = 0
        while i < j:
            if s[i] != s[j]:
                count += 1
            i += 1
            j -= 1
        return count

    def fewest(start, pieces):
        # Cheapest way to split s[start:] into this many pieces, trying every place to cut.
        if pieces == 1:
            return changes(start, n - 1)
        best = float("inf")
        for end in range(start, n - pieces + 1):
            best = min(best, changes(start, end) + fewest(end + 1, pieces - 1))
        return best

    return fewest(0, k)
