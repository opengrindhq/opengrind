def allocate_unfilled(bids: list[int], requests: list[int], stock: int) -> list[int]:
    n = len(bids)
    order = sorted(range(n), key=lambda i: -bids[i])
    unfilled = []
    start = 0
    while start < n:
        end = start
        while end < n and bids[order[end]] == bids[order[start]]:
            end += 1
        group = sorted(order[start:end])
        demand = sum(requests[i] for i in group)
        if stock >= demand:
            stock -= demand
        else:
            # Find the most full rounds the stock can pay for.
            lo, hi = 0, max(requests[i] for i in group)
            while lo < hi:
                mid = (lo + hi + 1) // 2
                needed = sum(min(requests[i], mid) for i in group)
                if needed <= stock:
                    lo = mid
                else:
                    hi = mid - 1
            rounds = lo
            # The next round can't finish: its units go to the first customers still waiting.
            extra = stock - sum(min(requests[i], rounds) for i in group)
            for i in group:
                got = min(requests[i], rounds)
                if requests[i] > rounds and extra > 0:
                    got += 1
                    extra -= 1
                if got < requests[i]:
                    unfilled.append(i)
            stock = 0
        start = end
    return sorted(unfilled)
