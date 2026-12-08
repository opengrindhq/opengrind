def max_bananas(bananas: int, capacity: int, distance: int) -> int:
    # Wrong on purpose: always carry the whole stock, with as few trips as it needs.
    stock = bananas
    for _ in range(distance):
        if stock <= 0:
            return 0
        trips = -(-stock // capacity)
        stock -= 2 * trips - 1
    return max(stock, 0)
