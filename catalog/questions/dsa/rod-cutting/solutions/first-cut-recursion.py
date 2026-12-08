def max_profit(length: int, price: list[int]) -> int:
    def best(size: int) -> int:
        if size == 0:
            return 0
        # Try every length for the first piece, then solve the rest the same way.
        return max(price[k - 1] + best(size - k) for k in range(1, size + 1))

    return best(length)
