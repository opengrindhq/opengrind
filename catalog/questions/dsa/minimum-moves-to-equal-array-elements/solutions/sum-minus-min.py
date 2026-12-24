def min_moves(nums: list[int]) -> int:
    # Each move leaves one element out, so that element falls one step behind the rest.
    lowest = nums[0]
    total = nums[0]
    for i in range(1, len(nums)):
        lowest = min(lowest, nums[i])
        total += nums[i]
    base = len(nums) * lowest  # what the total would be with every element at the smallest value
    moves = total - base
    return moves
