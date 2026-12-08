def count_copies(original: list[int], bounds: list[list[int]]) -> int:
    # Wrong on purpose: the pairs are intersected as given, without shifting them by the original's steps.
    low = max(pair[0] for pair in bounds)
    high = min(pair[1] for pair in bounds)
    return max(0, high - low + 1)
