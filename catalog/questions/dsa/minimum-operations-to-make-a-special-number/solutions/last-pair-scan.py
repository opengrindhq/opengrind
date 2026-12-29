def minimum_operations(num):
    n = len(num)
    best = n  # delete every digit: nothing is left, which reads as 0
    if "0" in num:
        best = n - 1  # keep a single 0
    for pair in ("00", "25", "50", "75"):
        tail = num.rfind(pair[1])
        if tail <= 0:
            continue
        head = num.rfind(pair[0], 0, tail)
        if head == -1:
            continue
        # Keep everything before head, then the pair itself.
        cost = n - 2 - head
        best = min(best, cost)
    return best
