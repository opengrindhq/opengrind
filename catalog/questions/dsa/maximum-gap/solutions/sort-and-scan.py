def maximum_gap(nums):
    ordered = sorted(nums)
    best = 0
    for i in range(1, len(ordered)):
        left = ordered[i - 1]
        right = ordered[i]
        gap = right - left
        best = max(best, gap)
    return best
