def largest_after_window_sort(order: list[int], window: int) -> list[int]:
    # Wrong on purpose: sort the block whose smallest value is largest.
    starts = range(len(order) - window + 1)
    best_start = max(starts, key=lambda s: min(order[s:s + window]))
    result = list(order)
    result[best_start:best_start + window] = sorted(order[best_start:best_start + window])
    return result
