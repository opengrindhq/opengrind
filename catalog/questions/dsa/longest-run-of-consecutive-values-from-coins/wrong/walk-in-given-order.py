def get_maximum_consecutive(coins):
    # Wrong on purpose: reads the coins in the order given and stops at the first one too big for the run.
    reach = 1
    for c in coins:
        if c > reach:
            break
        reach += c
    return reach
