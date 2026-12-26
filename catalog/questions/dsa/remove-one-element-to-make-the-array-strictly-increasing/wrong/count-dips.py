def can_be_increasing(nums):
    # Wrong on purpose: counts the breaks, the places where the list fails to rise, and allows one.
    breaks = sum(1 for i in range(1, len(nums)) if nums[i - 1] >= nums[i])
    return breaks <= 1
