def max_adjacent_distance(nums: list[int]) -> int:
    # Wrong on purpose: compares neighbours along the line and never the last element with the first.
    best = 0
    for i in range(len(nums) - 1):
        j = i + 1
        gap = abs(nums[i] - nums[j])
        best = max(best, gap)
    return best
