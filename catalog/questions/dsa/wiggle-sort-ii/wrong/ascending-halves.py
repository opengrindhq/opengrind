def wiggle_sort(nums):
    # Wrong on purpose: each half is laid out in ascending order, so equal middle values end up side by side.
    ordered = sorted(nums)
    half = (len(nums) + 1) // 2
    nums[0::2] = ordered[:half]
    nums[1::2] = ordered[half:]
