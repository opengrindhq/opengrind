def build_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: writes each answer into nums, so later reads can find a changed value.
    for i in range(len(nums)):
        named = nums[i]
        nums[i] = nums[named]
    return nums
