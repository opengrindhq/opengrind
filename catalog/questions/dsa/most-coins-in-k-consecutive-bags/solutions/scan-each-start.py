def maximum_coins(coins, k):
    lefts = {1}
    for start, end, _ in coins:
        lefts.add(start)
        lefts.add(max(1, end - k + 1))

    best = 0
    for left in lefts:
        right = left + k - 1
        total = 0
        for start, end, count in coins:
            shared = min(right, end) - max(left, start) + 1
            if shared > 0:
                total += count * shared
        best = max(best, total)
    return best
