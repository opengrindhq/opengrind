def ways_to_buy_pens_pencils(total, cost1, cost2):
    # Wrong on purpose: stops before a pen count that spends the whole budget.
    ways = 0
    a = 0
    while a * cost1 < total:
        ways += (total - a * cost1) // cost2 + 1
        a += 1
    return ways
