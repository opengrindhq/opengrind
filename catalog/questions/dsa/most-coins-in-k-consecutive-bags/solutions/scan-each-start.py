def maximum_coins(coins, k):
    lefts = {1}
    for start, end, _ in coins:
        lefts.add(start)
        lefts.add(max(1, end - k + 1))

    best = 0
    for left in lefts:
        right = left + k - 1
        held = []  # held[j]: the coins this run takes from stretch j
        for start, end, count in coins:
            shared = min(right, end) - max(left, start) + 1
            held.append(count * max(0, shared))
        total = sum(held)
        best = max(best, total)
    return best
