def max_bottles_drunk(num_bottles: int, num_exchange: int) -> int:
    drunk, empty, price = num_bottles, num_bottles, num_exchange
    while empty >= price:
        # Pay `price` empties, drink the full bottle, and it comes back as one empty.
        empty = empty - price + 1
        drunk += 1
        price += 1
    return drunk
