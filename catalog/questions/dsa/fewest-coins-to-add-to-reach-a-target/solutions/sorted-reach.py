def fewest_coins_to_add(coins: list[int], target: int) -> int:
    ordered = sorted(coins)
    # Every amount from 1 up to `reach` can be made.
    reach = 0
    added = 0
    i = 0
    while reach < target:
        missing = reach + 1
        if i < len(ordered) and ordered[i] <= missing:
            coin = ordered[i]
            i += 1
        else:
            coin = missing
            added += 1
        reach += coin
    return added
