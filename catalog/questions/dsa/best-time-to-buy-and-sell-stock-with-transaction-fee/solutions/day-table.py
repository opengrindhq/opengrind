def max_profit(prices: list[int], fee: int) -> int:
    n = len(prices)
    # no_share[i]: best cash on day i holding no share. with_share[i]: best value on day i holding one share.
    no_share = [0] * n
    with_share = [0] * n
    with_share[0] = -prices[0]
    for i in range(1, n):
        no_share[i] = max(no_share[i - 1], with_share[i - 1] + prices[i] - fee)
        with_share[i] = max(with_share[i - 1], no_share[i - 1] - prices[i])
    return no_share[n - 1]
