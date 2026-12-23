def max_profit(length: int, price: list[int]) -> int:
    def sell(size: int) -> int:
        # The most money a rod of `size` inches can make.
        if size == 0:
            return 0
        most = 0
        for k in range(1, size + 1):  # k is the length of the first piece
            rest = size - k
            first = price[k - 1]
            after = sell(rest)  # the most the rest can make
            total = first + after
            most = max(most, total)
        return most

    result = sell(length)
    return result
