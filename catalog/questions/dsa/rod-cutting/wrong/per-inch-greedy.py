def max_profit(length: int, price: list[int]) -> int:
    # Wrong on purpose: cut as many pieces as fit of the best price per inch, then sell the remainder.
    size = max(range(1, length + 1), key=lambda k: price[k - 1] / k)
    total = (length // size) * price[size - 1]
    if length % size:
        total += price[length % size - 1]
    return total
