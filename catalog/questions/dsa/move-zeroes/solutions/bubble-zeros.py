def move_zeroes(nums):
    n = len(nums)
    for end in range(n, 0, -1):
        for i in range(end - 1):
            if nums[i] == 0 and nums[i + 1] != 0:
                nums[i], nums[i + 1] = nums[i + 1], nums[i]
