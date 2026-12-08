def max_coin_value(coin: int) -> int:
    # Wrong on purpose: exchange the coin once and never exchange the new coins again.
    return max(coin, coin // 2 + coin // 3 + coin // 4)
