def max_bottles_drunk(num_bottles: int, num_exchange: int) -> int:
    drunk, empty, price = num_bottles, num_bottles, num_exchange
    while empty >= price:
        left = empty - price
        empty = left + 1  # the new bottle, once drunk, is an empty too
        drunk += 1
        price += 1
    return drunk
