def min_moves(nums: list[int]) -> int:
    # Wrong on purpose: uses one fewer element than there are, as if the smallest one were not counted.
    return sum(nums) - (len(nums) - 1) * min(nums)
