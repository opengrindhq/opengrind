def count_combinations(wheels: int) -> int:
    ways = 0
    for fours in range(wheels // 4 + 1):
        used = 4 * fours
        left = wheels - used
        twos = left // 2
        spare = left - 2 * twos
        if spare == 0:
            ways += 1
    return ways
