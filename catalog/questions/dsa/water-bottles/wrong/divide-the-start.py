def num_water_bottles(num_bottles: int, num_exchange: int) -> int:
    # Wrong on purpose: divides the starting count by the net loss without subtracting one first.
    return num_bottles + num_bottles // (num_exchange - 1)
