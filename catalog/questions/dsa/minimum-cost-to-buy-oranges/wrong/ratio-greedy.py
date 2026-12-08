def min_orange_cost(cost: list[int], w: int) -> int:
    # Wrong on purpose: always buy the cheapest packet per kilo that still fits.
    options = sorted((price / (i + 1), i + 1, price) for i, price in enumerate(cost) if price != -1)
    left, total = w, 0
    while left > 0:
        pick = next((o for o in options if o[1] <= left), None)
        if pick is None:
            return -1
        left -= pick[1]
        total += pick[2]
    return total
