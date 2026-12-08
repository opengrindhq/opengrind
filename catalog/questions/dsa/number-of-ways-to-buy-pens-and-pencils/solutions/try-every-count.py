def ways_to_buy_pens_pencils(total, cost1, cost2):
    ways = 0
    a = 0
    while a * cost1 <= total:
        b = 0
        while a * cost1 + b * cost2 <= total:
            ways += 1
            b += 1
        a += 1
    return ways
