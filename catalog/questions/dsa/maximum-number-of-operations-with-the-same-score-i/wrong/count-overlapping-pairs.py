def max_operations(nums: list[int]) -> int:
    # Wrong on purpose: slides one step at a time, so windows that share an element are both counted.
    target = nums[0] + nums[1]
    count = 0
    for i in range(len(nums) - 1):
        if nums[i] + nums[i + 1] == target:
            count += 1
    return count
