def maximum_coins(coins, k):
    starts = {1}
    for a, b, _ in coins:
        starts.add(a)
        starts.add(max(1, b + 1 - k))
    best = 0
    for s in starts:
        end = s + k - 1
        total = 0
        for a, b, c in coins:
            overlap = min(b, end) - max(a, s) + 1
            if overlap > 0:
                total += c * overlap
        best = max(best, total)
    return best
