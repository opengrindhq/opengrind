def min_difference(nums):
    # Wrong on purpose: all three moves come from the same end.
    if len(nums) <= 4:
        return 0
    values = sorted(nums)
    return min(values[-4] - values[0], values[-1] - values[3])
