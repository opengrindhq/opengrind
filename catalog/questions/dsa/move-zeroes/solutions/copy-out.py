def move_zeroes(nums):
    values = []
    for read in range(len(nums)):
        if nums[read] != 0:
            values.append(nums[read])
    while len(values) < len(nums):
        values.append(0)
    for i in range(len(nums)):
        nums[i] = values[i]
