def max_ice_cream(costs: list[int], coins: int) -> int:
    prices = sorted(costs)
    bought = 0
    for price in prices:
        if price > coins:
            break  # every later bar costs at least as much
        coins -= price
        bought += 1
    return bought
