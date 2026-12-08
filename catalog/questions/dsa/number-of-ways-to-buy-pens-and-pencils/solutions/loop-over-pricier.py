def ways_to_buy_pens_pencils(total: int, cost1: int, cost2: int) -> int:
    # Loop over how many of the pricier item you buy; the cheaper item fills whatever money is left.
    pricier, cheaper = max(cost1, cost2), min(cost1, cost2)
    ways = 0
    spent = 0
    while spent <= total:
        ways += (total - spent) // cheaper + 1
        spent += pricier
    return ways
