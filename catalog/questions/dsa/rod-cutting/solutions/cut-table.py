def max_profit(length: int, price: list[int]) -> int:
    best = [0] * (length + 1)
    for size in range(1, length + 1):
        # The first piece cut off has some length k; the rest of the rod is a shorter problem.
        best[size] = max(price[k - 1] + best[size - k] for k in range(1, size + 1))
    return best[length]
