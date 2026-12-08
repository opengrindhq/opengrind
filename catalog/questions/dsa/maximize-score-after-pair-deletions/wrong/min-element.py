def max_score(nums: list[int]) -> int:
    # Wrong on purpose: subtracts the smallest single element, even when two must stay.
    return sum(nums) - min(nums)
