def min_cost_to_move_chips(position: list[int]) -> int:
    best = len(position)
    for target in position:
        cost = 0
        for p in position:
            distance = abs(p - target)
            pay = distance % 2  # moves of 2 are free, so only a leftover step is paid
            cost += pay
        best = min(best, cost)
    return best
