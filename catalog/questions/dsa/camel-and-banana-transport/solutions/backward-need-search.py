def max_bananas(bananas: int, capacity: int, distance: int) -> int:
    def bananas_needed(count: int) -> int:
        # Bananas needed at the start so that count arrive, or the first need above the stock.
        need = count
        for _ in range(distance):
            # A trip that comes back drops capacity - 2, and the last drops capacity - 1. Round up.
            trips = max(1, -(-(need - 1) // (capacity - 2)))
            eaten = 2 * trips - 1  # trips forward and trips - 1 back, one banana each
            need += eaten
            if need > bananas:
                break
        return need

    low, high = 0, bananas
    while low < high:
        mid = (low + high + 1) // 2
        need = bananas_needed(mid)
        if need <= bananas:
            low = mid  # mid can arrive, so fewer is never the most
        else:
            high = mid - 1  # mid needs too many, so more does too
    return low
