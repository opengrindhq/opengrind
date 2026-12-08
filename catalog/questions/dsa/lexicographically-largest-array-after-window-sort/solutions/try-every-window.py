def largest_after_window_sort(order: list[int], window: int) -> list[int]:
    best = None
    for start in range(len(order) - window + 1):
        candidate = order[:start] + sorted(order[start:start + window]) + order[start + window:]
        if best is None or candidate > best:
            best = candidate
    return best
