def ways_to_buy_pens_pencils(total: int, cost1: int, cost2: int) -> int:
    # Try every pair of counts, one pair at a time, and count the pairs that fit.
    ways = 0
    pens = 0
    while pens * cost1 <= total:
        pencils = 0
        price = pens * cost1
        while price <= total:
            ways += 1
            pencils += 1
            price += cost2
        pens += 1
    return ways
