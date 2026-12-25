def min_patches(nums, n):
    # Every value below `missing` can already be made.
    missing, i, patches = 1, 0, 0
    while missing <= n:
        if i < len(nums) and nums[i] <= missing:
            x = nums[i]
            missing += x
            i += 1
        else:
            missing += missing
            patches += 1
    return patches
