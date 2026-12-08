def maximum_coins(coins, k):
    # Wrong on purpose: only runs that begin on the first bag of a stretch are tried.
    best = 0
    for start, _, _ in coins:
        end = start + k - 1
        total = 0
        for a, b, c in coins:
            overlap = min(b, end) - max(a, start) + 1
            if overlap > 0:
                total += c * overlap
        best = max(best, total)
    return best
