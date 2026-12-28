def array_change(nums, operations):
    position = {value: i for i, value in enumerate(nums)}
    for old_value, new_value in operations:
        i = position.pop(old_value)
        nums[i] = new_value
        position[new_value] = i
    return nums
