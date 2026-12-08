def min_moves2(nums: list[int]) -> int:
    # Only the numbers already in the list can be the best target, so try each one.
    return min(sum(abs(x - target) for x in nums) for target in nums)
