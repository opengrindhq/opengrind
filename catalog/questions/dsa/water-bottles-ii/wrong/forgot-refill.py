def max_bottles_drunk(num_bottles: int, num_exchange: int) -> int:
    # Wrong on purpose: the bottle drunk after a trade is never counted as empty again.
    drunk, empty, price = num_bottles, num_bottles, num_exchange
    while empty >= price:
        empty -= price
        drunk += 1
        price += 1
    return drunk
