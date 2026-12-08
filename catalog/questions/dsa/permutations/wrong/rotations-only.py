def permute(nums):
    # Wrong on purpose: returns only the rotations of the list, not every ordering.
    n = len(nums)
    return [nums[i:] + nums[:i] for i in range(n)]
