def create_target_array(nums: list[int], index: list[int]) -> list[int]:
    # Wrong on purpose: reads the pairs from the last one back to the first.
    target = []
    for i in range(len(nums) - 1, -1, -1):
        target.insert(index[i], nums[i])
    return target
