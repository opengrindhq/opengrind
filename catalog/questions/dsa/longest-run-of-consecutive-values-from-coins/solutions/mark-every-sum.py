def get_maximum_consecutive(coins):
    total = sum(coins)
    can = [False] * (total + 1)
    can[0] = True  # the empty choice
    for c in coins:
        # Go down from the total so each coin is used at most once.
        for s in range(total, c - 1, -1):
            if not can[s] and can[s - c]:
                can[s] = True
    m = 0
    while m <= total and can[m]:
        m += 1
    return m
