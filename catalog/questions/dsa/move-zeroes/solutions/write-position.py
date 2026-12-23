def move_zeroes(nums):
    write = 0  # the next free place at the front, never past read
    for read in range(len(nums)):
        if nums[read] != 0:
            nums[write] = nums[read]
            write += 1
    for i in range(write, len(nums)):
        nums[i] = 0
