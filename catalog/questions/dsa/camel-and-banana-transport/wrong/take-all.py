def max_bananas(bananas: int, capacity: int, distance: int) -> int:
    # Wrong on purpose: always carry the whole stock, with as few trips as it needs.
    stock = bananas
    for km in range(1, distance + 1):
        if stock <= 0:
            return 0
        trips = -(-stock // capacity)
        last_load = stock - (trips - 1) * capacity
        eaten = 2 * trips - 1
        stock -= eaten
    return max(stock, 0)
