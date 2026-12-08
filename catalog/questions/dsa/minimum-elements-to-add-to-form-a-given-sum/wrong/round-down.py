def min_elements(nums: list[int], limit: int, goal: int) -> int:
    # Wrong on purpose: drops the remainder, so a partly filled last step is never counted.
    gap = abs(goal - sum(nums))
    return gap // limit
