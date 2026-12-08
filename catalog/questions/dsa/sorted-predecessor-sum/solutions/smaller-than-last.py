def predecessor_sum(nums: list[int]) -> int:
    target = nums[-1]
    return sum(x for x in nums if x < target)
