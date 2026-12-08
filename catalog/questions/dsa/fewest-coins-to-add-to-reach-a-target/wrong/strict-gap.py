def fewest_coins_to_add(coins: list[int], target: int) -> int:
    # Wrong on purpose: a coin exactly one above the reach is treated as a gap.
    reach = 0
    added = 0
    i = 0
    ordered = sorted(coins)
    while reach < target:
        if i < len(ordered) and ordered[i] <= reach:
            reach += ordered[i]
            i += 1
        else:
            reach += reach + 1
            added += 1
    return added
