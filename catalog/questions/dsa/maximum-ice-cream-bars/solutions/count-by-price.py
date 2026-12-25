def max_ice_cream(costs: list[int], coins: int) -> int:
    highest = max(costs)
    counts = [0] * (highest + 1)
    for price in costs:
        counts[price] += 1
    bought = 0
    for price in range(1, highest + 1):
        most = coins // price  # how many bars the coins cover at this price
        affordable = min(counts[price], most)
        spend = affordable * price
        bought += affordable
        coins -= spend
        if affordable < counts[price]:
            break  # the coins left are below this price
    return bought
