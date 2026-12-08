def predecessor_sum(nums: list[int]) -> int:
    # Wrong on purpose: adds values up to and including the target, then removes the target once.
    target = nums[-1]
    return sum(x for x in nums if x <= target) - target
