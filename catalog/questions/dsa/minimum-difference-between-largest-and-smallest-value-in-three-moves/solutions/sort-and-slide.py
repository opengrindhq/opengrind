def min_difference(nums):
    if len(nums) <= 4:
        return 0
    values = sorted(nums)
    n = len(values)
    # p values come off the bottom and 3 - p off the top, so the kept block runs from p to n - 4 + p.
    return min(values[n - 4 + p] - values[p] for p in range(4))
