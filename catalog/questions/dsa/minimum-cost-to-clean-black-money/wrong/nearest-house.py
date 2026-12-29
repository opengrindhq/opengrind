def min_cost(houses: list[int]) -> int:
    # Wrong on purpose: each amount goes to the nearest house with room, whoever else needs that room.
    left = list(houses)
    n = len(left)
    total = 0
    for black in range(n):
        distance = 1
        while left[black] < 0:
            for white in (black - distance, black + distance):
                if 0 <= white < n and left[white] > 0 and left[black] < 0:
                    units = min(-left[black], left[white])
                    left[black] += units
                    left[white] -= units
                    total += units * distance
            distance += 1
    return total
