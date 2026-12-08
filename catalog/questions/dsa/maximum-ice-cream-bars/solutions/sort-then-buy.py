def max_ice_cream(costs: list[int], coins: int) -> int:
    bought = 0
    for price in sorted(costs):
        if price > coins:
            break
        coins -= price
        bought += 1
    return bought
