def longest_span(a1: list[int], a2: list[int]) -> int:
    first = {0: -1}  # each total's first position; 0 comes before the arrays
    total = 0
    best = 0
    for k in range(len(a1)):
        gain = a1[k] - a2[k]
        total += gain
        length = 0
        if total in first:
            before = first[total]
            length = k - before  # the gains after before, up to k, cancel out
        else:
            first[total] = k  # only the first position, never a later one
        best = max(best, length)
    return best
