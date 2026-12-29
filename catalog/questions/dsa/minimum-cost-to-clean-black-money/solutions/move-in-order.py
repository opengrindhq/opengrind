def min_cost(houses: list[int]) -> int:
    left = list(houses)  # below zero: money still to move, above zero: room still free
    total = 0
    white = 0
    for black in range(len(left)):
        while left[black] < 0:
            while left[white] <= 0:
                white += 1
            units = min(-left[black], left[white])
            distance = abs(white - black)
            cost = units * distance
            left[black] += units
            left[white] -= units
            total += cost
    return total
