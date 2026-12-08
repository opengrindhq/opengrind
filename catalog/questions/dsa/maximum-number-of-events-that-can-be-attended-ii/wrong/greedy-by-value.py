def max_value(events: list[list[int]], k: int) -> int:
    # Wrong on purpose: take the most valuable events first, whenever they still fit.
    chosen = []
    total = 0
    for start, end, value in sorted(events, key=lambda e: -e[2]):
        if len(chosen) < k and all(end < s or start > e for s, e in chosen):
            chosen.append((start, end))
            total += value
    return total
