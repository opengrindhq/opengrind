from collections import deque


def minimum_coins(prices: list[int]) -> int:
    n = len(prices)
    # cost[f] is the fewest coins to own fruits f up to n, given that fruit f is bought. Past the end, cost is 0.
    cost = [0] * (n + 2)
    # Candidates for the next purchase, oldest (largest number) at the front. Costs rise towards the back.
    window = deque([n + 1])
    for f in range(n, 0, -1):
        price = prices[f - 1]
        reach = min(2 * f + 1, n + 1)  # the next purchase comes no later than this; n + 1 means there is none
        if f < n:
            newer = f + 1
            while window and cost[window[-1]] >= cost[newer]:
                beaten = window.pop()  # no cheaper than newer, and it goes out of reach sooner
            window.append(newer)
        while window[0] > reach:
            expired = window.popleft()  # out of reach for f, and for every smaller fruit too
        pick = window[0]
        total = price + cost[pick]
        cost[f] = total
    return cost[1]
