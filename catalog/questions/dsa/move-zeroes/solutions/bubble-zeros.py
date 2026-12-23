def move_zeroes(nums):
    # After each walk, the place at last is settled.
    for last in range(len(nums) - 1, 0, -1):
        for i in range(last):
            right = i + 1
            if nums[i] == 0 and nums[right] != 0:
                nums[i], nums[right] = nums[right], nums[i]
