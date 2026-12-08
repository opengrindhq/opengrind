def array_change(nums, operations):
    position = {value: i for i, value in enumerate(nums)}
    for old, new in operations:
        i = position.pop(old)
        nums[i] = new
        position[new] = i
    return nums
