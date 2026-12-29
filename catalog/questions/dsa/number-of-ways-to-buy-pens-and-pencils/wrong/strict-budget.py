def ways_to_buy_pens_pencils(total, cost1, cost2):
    # Wrong on purpose: stops before a pen count that spends the whole budget.
    ways = 0
    spent = 0
    while spent < total:
        left = total - spent
        most = left // cost2
        choices = most + 1
        ways += choices
        spent += cost1
    return ways
