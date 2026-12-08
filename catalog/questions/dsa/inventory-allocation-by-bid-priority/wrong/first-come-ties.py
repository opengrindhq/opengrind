def allocate_unfilled(bids: list[int], requests: list[int], stock: int) -> list[int]:
    # Wrong on purpose: equal bids are served one customer at a time, in index order, instead of in turns.
    order = sorted(range(len(bids)), key=lambda i: (-bids[i], i))
    unfilled = []
    for i in order:
        take = min(requests[i], stock)
        stock -= take
        if take < requests[i]:
            unfilled.append(i)
    return sorted(unfilled)
