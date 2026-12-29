def longest_span(a1: list[int], a2: list[int]) -> int:
    # Wrong on purpose: keeps the latest position of each total, so long spans are missed.
    latest = {0: -1}
    total = 0
    best = 0
    for k in range(len(a1)):
        gain = a1[k] - a2[k]
        total += gain
        if total in latest:
            before = latest[total]
            length = k - before
            best = max(best, length)
        latest[total] = k
    return best
