def largest_after_window_sort(order: list[int], window: int) -> list[int]:
    n = len(order)
    best_start, best_drop = 0, -1
    for start in range(n - window + 1):
        # The first position sorting this block would lower, or n if the block is already in order.
        drop = n
        smallest = order[start + window - 1]
        for i in range(start + window - 2, start - 1, -1):
            if order[i] > smallest:
                drop = i
            else:
                smallest = order[i]
        # On a tie the earlier start stays: its block ends sooner.
        if drop > best_drop:
            best_start, best_drop = start, drop
    end = best_start + window
    return order[:best_start] + sorted(order[best_start:end]) + order[end:]
