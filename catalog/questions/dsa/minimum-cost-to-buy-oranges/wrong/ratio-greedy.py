def min_orange_cost(cost: list[int], w: int) -> int:
    # Wrong on purpose: always buy the packet with the lowest price for each kilo that still fits.
    options = sorted((price / (i + 1), i + 1, price) for i, price in enumerate(cost) if price != -1)
    left, total = w, 0
    while left > 0:
        pick = next((o for o in options if o[1] <= left), None)
        if pick is None:
            return -1
        _, size, price = pick
        left -= size
        total += price
    return total
