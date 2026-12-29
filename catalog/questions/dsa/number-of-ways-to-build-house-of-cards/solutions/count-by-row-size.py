def count_houses(n: int) -> int:
    ways = [0] * (n + 1)
    ways[0] = 1  # no cards: one way, build nothing
    widest = (n + 1) // 3  # the widest row that n cards can pay for
    for t in range(1, widest + 1):
        cost = 3 * t - 1
        # Going down from n means each row size is used at most once.
        for total in range(n, cost - 1, -1):
            rest = total - cost
            skip = ways[total]  # houses without this row
            take = ways[rest]  # houses that get this row underneath
            ways[total] = skip + take
    return ways[n]
