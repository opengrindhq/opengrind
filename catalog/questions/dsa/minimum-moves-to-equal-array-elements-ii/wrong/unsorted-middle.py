def min_moves2(nums: list[int]) -> int:
    # Wrong on purpose: takes the middle slot of the list as given, without sorting it.
    target = nums[len(nums) // 2]
    return sum(abs(x - target) for x in nums)
