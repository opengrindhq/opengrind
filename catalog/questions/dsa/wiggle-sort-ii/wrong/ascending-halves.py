def wiggle_sort(nums):
    # Wrong on purpose: each half is laid out in ascending order, so equal middle values end up side by side.
    ordered = sorted(nums)
    n = len(nums)
    half = (n + 1) // 2
    small = 0
    large = half
    for i in range(n):
        if i % 2 == 0:
            pick = small  # the place in the sorted copy to take from
            small += 1
        else:
            pick = large
            large += 1
        nums[i] = ordered[pick]
