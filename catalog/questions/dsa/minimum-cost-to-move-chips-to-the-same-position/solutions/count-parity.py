def min_cost_to_move_chips(position: list[int]) -> int:
    odd = 0
    for p in position:
        if p % 2 != 0:
            odd += 1
    even = len(position) - odd
    return min(odd, even)  # the smaller group changes sides, one paid step per chip
