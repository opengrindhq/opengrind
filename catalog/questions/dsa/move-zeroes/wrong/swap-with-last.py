def move_zeroes(nums):
    # Wrong on purpose: swaps each zero with the last value still in use.
    end = len(nums) - 1
    i = 0
    while i < end:
        if nums[i] == 0:
            nums[i], nums[end] = nums[end], nums[i]
            end -= 1
        else:
            i += 1
