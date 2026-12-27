def allocate_unfilled(bids: list[int], requests: list[int], stock: int) -> list[int]:
    n = len(bids)
    # Highest bid first. The sort is stable, so equal bids stay in index order.
    order = sorted(range(n), key=lambda i: -bids[i])
    got = [0] * n
    start = 0
    while start < n:
        bid = bids[order[start]]
        waiting = []  # the customers with this bid who still want a unit
        end = start
        while end < n and bids[order[end]] == bid:
            if requests[order[end]] > 0:
                waiting.append(order[end])
            end += 1
        rounds = 0
        while waiting and stock > 0:
            rounds += 1
            still = []
            for i in waiting:
                if stock > 0:
                    got[i] += 1
                    stock -= 1
                if got[i] < requests[i]:
                    still.append(i)
            waiting = still
        start = end
    return [i for i in range(n) if got[i] < requests[i]]
