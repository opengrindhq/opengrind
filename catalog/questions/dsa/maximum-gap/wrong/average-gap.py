def maximum_gap(nums):
    # Wrong on purpose: assumes the values are spread evenly, so every step is the average step.
    if len(nums) < 2:
        return 0
    return (max(nums) - min(nums)) // (len(nums) - 1)
