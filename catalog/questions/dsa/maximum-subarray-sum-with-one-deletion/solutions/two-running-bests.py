def maximum_sum(arr: list[int]) -> int:
    keep = arr[0]  # best sum of a part ending here, with nothing deleted
    skip = float("-inf")  # best sum of a part ending here, with one element deleted
    best = arr[0]
    for i in range(1, len(arr)):
        x = arr[i]
        longer_skip = skip + x  # the deletion came earlier, so x joins that part
        longer_keep = keep + x  # nothing is deleted, and x joins that part
        # Deleting x leaves the best part that ended just before it.
        skip = max(longer_skip, keep)
        keep = max(longer_keep, x)
        best = max(best, keep, skip)
    return best
