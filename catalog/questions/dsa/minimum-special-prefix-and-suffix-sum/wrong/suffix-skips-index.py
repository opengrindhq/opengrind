def min_special_sum(arr: list[int]) -> int:
    # Wrong on purpose: the second part starts after index i, so arr[i] is counted only once.
    best = None
    for i in range(len(arr)):
        special = sum(arr[: i + 1]) + sum(arr[i + 1 :])
        if best is None or special < best:
            best = special
    return best
