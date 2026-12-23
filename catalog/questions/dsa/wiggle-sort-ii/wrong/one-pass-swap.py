def wiggle_sort(nums):
    # Wrong on purpose: one left-to-right pass that swaps a neighbouring pair when it breaks the pattern.
    for i in range(len(nums) - 1):
        left, right = nums[i], nums[i + 1]
        if (i % 2 == 0 and left > right) or (i % 2 == 1 and left < right):
            nums[i], nums[i + 1] = right, left
