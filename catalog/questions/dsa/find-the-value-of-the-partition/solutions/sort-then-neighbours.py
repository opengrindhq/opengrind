def find_value_of_partition(nums):
    ordered = sorted(nums)
    best = None
    for i in range(1, len(ordered)):
        low = ordered[i - 1]
        high = ordered[i]
        gap = high - low
        if best is None or gap < best:
            best = gap
    return best
