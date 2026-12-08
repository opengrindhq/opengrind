def maximum_sum(arr: list[int]) -> int:
    keep = arr[0]  # best sum of a part ending here, with nothing deleted
    skip = float("-inf")  # best sum of a part ending here, with one element deleted
    best = arr[0]
    for x in arr[1:]:
        # Deleting x leaves the best part that ended just before it.
        skip = max(skip + x, keep)
        keep = max(keep + x, x)
        best = max(best, keep, skip)
    return best
