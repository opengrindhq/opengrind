def num_water_bottles(num_bottles: int, num_exchange: int) -> int:
    # Wrong on purpose: trades only the starting empties and never the bottles that come back.
    return num_bottles + num_bottles // num_exchange
