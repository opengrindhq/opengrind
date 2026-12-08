def build_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: writes each answer back into nums, so later reads see changed values.
    for i in range(len(nums)):
        nums[i] = nums[nums[i]]
    return nums
