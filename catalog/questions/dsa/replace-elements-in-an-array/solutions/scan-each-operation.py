def array_change(nums, operations):
    for old, new in operations:
        for i in range(len(nums)):
            if nums[i] == old:
                nums[i] = new
                break
    return nums
