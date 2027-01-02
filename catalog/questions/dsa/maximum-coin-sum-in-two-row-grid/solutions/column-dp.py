def max_coins(grid: list[list[int]]) -> int:
    # empty: the best total when the latest column has no coin; taken: when it has one.
    empty, taken = 0, 0
    for top, bottom in zip(grid[0], grid[1]):
        coin = max(top, bottom)
        empty, taken = max(empty, taken), empty + coin
    return max(empty, taken)
