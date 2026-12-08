def minimum_operations(num):
    # Wrong on purpose: when no ending fits, it deletes every digit, even when a lone 0 could stay.
    n = len(num)
    best = n
    for pair in ("00", "25", "50", "75"):
        tail = num.rfind(pair[1])
        if tail <= 0:
            continue
        head = num.rfind(pair[0], 0, tail)
        if head == -1:
            continue
        best = min(best, n - 2 - head)
    return best
