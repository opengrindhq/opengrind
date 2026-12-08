def max_coin_value(coin: int) -> int:
    memo = {0: 0}

    def best(v: int) -> int:
        if v not in memo:
            memo[v] = max(v, best(v // 2) + best(v // 3) + best(v // 4))
        return memo[v]

    return best(coin)
