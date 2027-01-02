def minimum_coins(prices: list[int]) -> int:
    n = len(prices)
    # cost[f] is the fewest coins to own fruits f up to n, given that fruit f is bought. Past the end, cost is 0.
    cost = [0] * (n + 2)
    for f in range(n, 0, -1):
        price = prices[f - 1]
        reach = min(2 * f + 1, n + 1)  # the next purchase comes no later than this; n + 1 means there is none
        pick = f + 1
        for other in range(f + 2, reach + 1):
            if cost[other] < cost[pick]:
                pick = other
        total = price + cost[pick]
        cost[f] = total
    return cost[1]
