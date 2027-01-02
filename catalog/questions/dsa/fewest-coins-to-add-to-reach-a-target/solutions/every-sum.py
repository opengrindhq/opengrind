def fewest_coins_to_add(coins: list[int], target: int) -> int:
    # `sums` holds every total from 0 to target that some group of the coins makes.
    sums = {0}
    missing = 1
    added = 0
    i = 0
    while i < len(coins) or missing <= target:
        if i < len(coins):
            coin = coins[i]
            i += 1
        else:
            coin = missing
            added += 1
        sums |= {s + coin for s in sums if s + coin <= target}
        while missing in sums:
            missing += 1
    return added
