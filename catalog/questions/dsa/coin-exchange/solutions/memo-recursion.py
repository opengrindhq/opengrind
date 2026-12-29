def max_coin_value(coin: int) -> int:
    memo = {0: 0}

    def best(v: int) -> int:
        if v not in memo:
            half, third, quarter = v // 2, v // 3, v // 4
            from_half = best(half)
            from_third = best(third)
            from_quarter = best(quarter)
            exchanged = from_half + from_third + from_quarter
            memo[v] = max(v, exchanged)
        return memo[v]

    return best(coin)
