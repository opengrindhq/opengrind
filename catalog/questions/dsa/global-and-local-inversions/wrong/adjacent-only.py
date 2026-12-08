def is_ideal_permutation(nums):
    # Wrong on purpose: only looks at neighbours, so it never sees pairs two or more places apart.
    for i in range(len(nums) - 1):
        if nums[i] > nums[i + 1] and nums[i] - nums[i + 1] != 1:
            return False
    return True
