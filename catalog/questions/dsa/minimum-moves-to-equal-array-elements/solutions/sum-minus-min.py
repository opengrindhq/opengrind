def min_moves(nums: list[int]) -> int:
    # Each move leaves one element out, so that element falls one step behind the rest.
    return sum(nums) - len(nums) * min(nums)
