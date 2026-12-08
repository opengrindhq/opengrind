def min_cost_to_move_chips(position: list[int]) -> int:
    # Wrong: calculates distance to median assuming each step costs 1
    pos = sorted(position)
    med = pos[len(pos) // 2]
    return sum(abs(p - med) for p in pos)
