def array_change(nums, operations):
    for old_value, new_value in operations:
        for i in range(len(nums)):
            if nums[i] == old_value:
                nums[i] = new_value
                break
    return nums
