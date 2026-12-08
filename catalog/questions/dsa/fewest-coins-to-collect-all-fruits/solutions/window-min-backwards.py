from collections import deque


def minimum_coins(prices: list[int]) -> int:
    n = len(prices)
    # cost[f] is the fewest coins to own fruits f up to n, given that fruit f is bought. Past the end, cost is 0.
    cost = [0] * (n + 2)
    # Candidates for the next purchase, oldest (largest number) at the front. Costs rise towards the back.
    window = deque([n + 1])
    for f in range(n, 0, -1):
        if f < n:
            # A newer candidate that is no dearer outlasts an older one, so the older one can go.
            while window and cost[window[-1]] >= cost[f + 1]:
                window.pop()
            window.append(f + 1)
        # Fruits past 2 * f + 1 can't follow fruit f, and they stay out of range from now on.
        while window[0] > 2 * f + 1:
            window.popleft()
        cost[f] = prices[f - 1] + cost[window[0]]
    return cost[1]
