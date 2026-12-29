def max_weight(intervals):
    # Wrong on purpose: take the heaviest interval first, then the next heaviest that still fits.
    order = sorted(range(len(intervals)), key=lambda i: -intervals[i][2])
    taken = []
    total = 0
    for i in order:
        start, end, weight = intervals[i]
        if len(taken) < 4 and all(end < s or start > e for s, e in taken):
            taken.append((start, end))
            total += weight
    return total
