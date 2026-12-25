def num_water_bottles(num_bottles: int, num_exchange: int) -> int:
    rest = num_bottles - 1  # one empty is put aside
    cost = num_exchange - 1  # a trade uses the one aside and gives one back
    trades = rest // cost
    return num_bottles + trades
