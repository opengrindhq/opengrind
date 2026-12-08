def min_difference(nums):
    # Wrong on purpose: always change the three largest values.
    if len(nums) <= 4:
        return 0
    values = sorted(nums)
    return values[-4] - values[0]
