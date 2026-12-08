def min_cost_to_move_chips(position: list[int]) -> int:
    # Wrong: always moves to the position of the first chip
    target_parity = position[0] % 2
    return sum(1 for p in position if p % 2 != target_parity)
