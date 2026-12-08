def move_zeroes(nums):
    values = [value for value in nums if value != 0]
    nums[:] = values + [0] * (len(nums) - len(values))
