def minimum_pair_merges(nums: list[int]) -> int:
    # Wrong on purpose: merges the first out-of-order pair from the left, not the pair with the smallest sum.
    nums = list(nums)
    steps = 0
    while any(nums[i] > nums[i + 1] for i in range(len(nums) - 1)):
        i = next(i for i in range(len(nums) - 1) if nums[i] > nums[i + 1])
        nums[i:i + 2] = [nums[i] + nums[i + 1]]
        steps += 1
    return steps
