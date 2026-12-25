def num_water_bottles(num_bottles: int, num_exchange: int) -> int:
    drunk = num_bottles
    empty = num_bottles
    while empty >= num_exchange:
        fresh = empty // num_exchange
        left = empty % num_exchange
        drunk += fresh
        empty = left + fresh  # each new bottle leaves an empty too
    return drunk
