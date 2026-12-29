def ways_to_buy_pens_pencils(total: int, cost1: int, cost2: int) -> int:
    # Loop over how many of the pricier item you buy; the cheaper item fills whatever money is left.
    pricier, cheaper = max(cost1, cost2), min(cost1, cost2)
    ways = 0
    spent = 0
    while spent <= total:
        left = total - spent
        most = left // cheaper
        choices = most + 1  # 0, 1, ... up to `most` of the cheaper item
        ways += choices
        spent += pricier
    return ways
