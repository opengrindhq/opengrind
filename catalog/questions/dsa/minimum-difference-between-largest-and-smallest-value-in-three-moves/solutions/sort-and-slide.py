def min_difference(nums):
    n = len(nums)
    if n <= 4:
        return 0  # at most one value is left unchanged
    values = sorted(nums)
    best = values[-1] - values[0]
    for bottom in range(4):
        top = 3 - bottom  # the moves not used at the bottom are used at the top
        last = n - 1 - top
        low = values[bottom]
        high = values[last]
        gap = high - low
        best = min(best, gap)
    return best
