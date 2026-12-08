def max_ice_cream(costs: list[int], coins: int) -> int:
    # Wrong on purpose: the loop stops one price short of the dearest bar.
    highest = max(costs)
    counts = [0] * (highest + 1)
    for price in costs:
        counts[price] += 1
    bought = 0
    for price in range(1, highest):
        affordable = min(counts[price], coins // price)
        bought += affordable
        coins -= affordable * price
        if affordable < counts[price]:
            break
    return bought
