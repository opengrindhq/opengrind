def max_width_ramp(nums: list[int]) -> int:
    starts = []
    for i, value in enumerate(nums):
        # Only a position lower than everything before it can start a ramp that nothing earlier beats.
        if not starts or value < nums[starts[-1]]:
            starts.append(i)
    best = 0
    for j in range(len(nums) - 1, -1, -1):
        while starts and nums[starts[-1]] <= nums[j]:
            best = max(best, j - starts.pop())
    return best
