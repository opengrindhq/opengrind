def num_water_bottles(num_bottles: int, num_exchange: int) -> int:
    # Each trade shrinks the pile of empties by num_exchange - 1.
    trades = (num_bottles - 1) // (num_exchange - 1)
    return num_bottles + trades
