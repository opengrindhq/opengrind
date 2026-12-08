def move_zeroes(nums):
    # Wrong on purpose: the zero fill stops one place short.
    write = 0
    for read in range(len(nums)):
        if nums[read] != 0:
            nums[write] = nums[read]
            write += 1
    for i in range(write, len(nums) - 1):
        nums[i] = 0
