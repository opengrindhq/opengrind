def max_value(events: list[list[int]], k: int) -> int:
    # Wrong on purpose: take the most valuable events first, whenever they still fit.
    order = sorted(range(len(events)), key=lambda i: -events[i][2])
    chosen = []
    total = 0
    for i in order:
        start, end, value = events[i]
        if len(chosen) < k and all(end < s or start > e for s, e in chosen):
            chosen.append((start, end))
            total += value
    return total
