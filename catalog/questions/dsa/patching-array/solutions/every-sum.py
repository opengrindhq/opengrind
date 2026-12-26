def min_patches(nums, n):
    # `sums` holds every total from 0 to n that some of the numbers make.
    sums, gap, i, patches = {0}, 1, 0, 0
    while i < len(nums) or gap <= n:
        if i < len(nums):
            x = nums[i]
            i += 1
        else:
            x = gap
            patches += 1
        sums |= {s + x for s in sums if s + x <= n}
        while gap in sums:
            gap += 1
    return patches
