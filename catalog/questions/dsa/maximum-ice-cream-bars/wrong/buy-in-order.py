def max_ice_cream(costs: list[int], coins: int) -> int:
    # Wrong on purpose: buys the bars in the order they are listed.
    bought = 0
    for price in costs:
        if price <= coins:
            coins -= price
            bought += 1
    return bought
