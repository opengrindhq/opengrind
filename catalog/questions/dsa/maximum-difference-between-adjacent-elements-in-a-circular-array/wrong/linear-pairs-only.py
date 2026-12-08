def max_adjacent_distance(nums: list[int]) -> int:
    # Wrong on purpose: compares neighbours along the line and never the last element with the first.
    best = 0
    for i in range(len(nums) - 1):
        best = max(best, abs(nums[i] - nums[i + 1]))
    return best
