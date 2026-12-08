def min_operations(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts values equal to k too, though they already meet the goal.
    return sum(1 for value in nums if value <= k)
