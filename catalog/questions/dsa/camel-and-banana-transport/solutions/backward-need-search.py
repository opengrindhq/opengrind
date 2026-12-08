def max_bananas(bananas: int, capacity: int, distance: int) -> int:
    def reachable(count: int) -> bool:
        need = count
        for _ in range(distance):
            if need == 0:
                return True
            trips = max(1, -(-(need - 1) // (capacity - 2)))
            # trips forward and trips back eat 2 * trips - 1 bananas on this km
            need += 2 * trips - 1
            if need > bananas:
                return False
        return need <= bananas

    low, high = 0, bananas
    while low < high:
        mid = (low + high + 1) // 2
        if reachable(mid):
            low = mid
        else:
            high = mid - 1
    return low
