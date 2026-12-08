def max_profit(length: int, price: list[int]) -> int:
    # Wrong on purpose: only the uncut rod or one cut into two pieces.
    best = price[length - 1]
    for k in range(1, length):
        best = max(best, price[k - 1] + price[length - k - 1])
    return best
