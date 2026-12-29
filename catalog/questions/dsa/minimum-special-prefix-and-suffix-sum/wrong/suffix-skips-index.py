def min_special_sum(arr: list[int]) -> int:
    # Wrong on purpose: the second part starts after index i, so arr[i] is counted only once.
    best = None
    for i in range(len(arr)):
        first = sum(arr[: i + 1])
        second = sum(arr[i + 1 :])
        special = first + second
        if best is None or special < best:
            best = special
    return best
