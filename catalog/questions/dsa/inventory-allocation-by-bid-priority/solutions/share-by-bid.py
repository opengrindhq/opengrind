def allocate_unfilled(bids: list[int], requests: list[int], stock: int) -> list[int]:
    order = sorted(range(len(bids)), key=lambda i: -bids[i])
    unfilled = []
    pos = 0
    while pos < len(order):
        end = pos
        while end < len(order) and bids[order[end]] == bids[order[pos]]:
            end += 1
        group = sorted(order[pos:end])
        demand = sum(requests[i] for i in group)
        if stock >= demand:
            stock -= demand
        else:
            lo, hi = 0, max(requests[i] for i in group)
            while lo < hi:
                mid = (lo + hi + 1) // 2
                if sum(min(requests[i], mid) for i in group) <= stock:
                    lo = mid
                else:
                    hi = mid - 1
            extra = stock - sum(min(requests[i], lo) for i in group)
            for i in group:
                got = min(requests[i], lo)
                if requests[i] > lo and extra > 0:
                    got += 1
                    extra -= 1
                if got < requests[i]:
                    unfilled.append(i)
            stock = 0
        pos = end
    return sorted(unfilled)
