def maximum_sum(arr: list[int]) -> int:
    # Wrong on purpose: the best starts at 0, so deleting everything counts as an answer.
    keep = arr[0]
    skip = float("-inf")
    best = 0
    for x in arr[1:]:
        skip = max(skip + x, keep)
        keep = max(keep + x, x)
        best = max(best, keep, skip)
    return best
