def create_target_array(nums: list[int], index: list[int]) -> list[int]:
    # Wrong on purpose: reads the pairs from the last one back to the first.
    target = []
    for i in range(len(nums) - 1, -1, -1):
        value, pos = nums[i], index[i]
        target.insert(pos, value)
    return target
