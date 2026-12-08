def min_patches(nums, n):
    # Wrong on purpose: a list number must be strictly smaller than the gap to be used.
    missing, i, patches = 1, 0, 0
    while missing <= n:
        if i < len(nums) and nums[i] < missing:
            missing += nums[i]
            i += 1
        else:
            missing += missing
            patches += 1
    return patches
