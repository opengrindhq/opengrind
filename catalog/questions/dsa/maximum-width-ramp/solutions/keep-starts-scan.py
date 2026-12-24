def max_width_ramp(nums: list[int]) -> int:
    starts = []
    for p in range(len(nums)):
        # A position is a useful start only if it is lower than everything before it.
        if not starts or nums[p] < nums[starts[-1]]:
            starts.append(p)
    best = 0
    for q in range(len(nums) - 1, -1, -1):
        while starts and nums[starts[-1]] <= nums[q]:
            start = starts.pop()  # every later q is closer to it, so it is done
            spread = q - start
            best = max(best, spread)
    return best
