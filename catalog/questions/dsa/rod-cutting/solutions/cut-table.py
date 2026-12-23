def max_profit(length: int, price: list[int]) -> int:
    best = [0] * (length + 1)  # best[size] is the most money a rod of `size` inches can make
    for size in range(1, length + 1):
        for k in range(1, size + 1):  # k is the length of the first piece
            rest = size - k
            first = price[k - 1]
            total = first + best[rest]  # rest is shorter, so best[rest] is final
            best[size] = max(best[size], total)
    return best[length]
