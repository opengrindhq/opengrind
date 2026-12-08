def min_cost(price: list[list[int]]) -> int:
    # Wrong on purpose: from each station, take the cheapest ticket forward and never look back.
    n = len(price)
    cur = 0
    total = 0
    while cur < n - 1:
        nxt = min(range(cur + 1, n), key=lambda j: price[cur][j])
        total += price[cur][nxt]
        cur = nxt
    return total
