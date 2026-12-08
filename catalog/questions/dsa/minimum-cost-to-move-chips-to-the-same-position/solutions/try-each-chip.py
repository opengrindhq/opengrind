def min_cost_to_move_chips(position: list[int]) -> int:
    best = len(position)
    for target in position:
        cost = 0
        for p in position:
            if (p - target) % 2 != 0:
                cost += 1
        best = min(best, cost)
    return best
