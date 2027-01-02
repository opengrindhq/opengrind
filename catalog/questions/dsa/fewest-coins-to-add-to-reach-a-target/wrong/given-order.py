def fewest_coins_to_add(coins: list[int], target: int) -> int:
    # Wrong on purpose: the coins are taken in the order given, so a big coin blocks the small ones behind it.
    reach = 0
    added = 0
    i = 0
    while reach < target:
        missing = reach + 1
        if i < len(coins) and coins[i] <= missing:
            coin = coins[i]
            i += 1
        else:
            coin = missing
            added += 1
        reach += coin
    return added
