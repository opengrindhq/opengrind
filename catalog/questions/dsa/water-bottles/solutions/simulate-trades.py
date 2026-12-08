def num_water_bottles(num_bottles: int, num_exchange: int) -> int:
    drunk = num_bottles
    empty = num_bottles
    while empty >= num_exchange:
        fresh = empty // num_exchange
        drunk += fresh
        empty = empty % num_exchange + fresh
    return drunk
