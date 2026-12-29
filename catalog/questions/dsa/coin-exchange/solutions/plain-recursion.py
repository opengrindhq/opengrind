def max_coin_value(coin: int) -> int:
    def best(v: int) -> int:
        if v < 2:
            return v  # a coin of 0 or 1 only exchanges for coins worth 0
        exchanged = 0
        for part in (2, 3, 4):
            exchanged += best(v // part)
        result = max(v, exchanged)
        return result

    return best(coin)
