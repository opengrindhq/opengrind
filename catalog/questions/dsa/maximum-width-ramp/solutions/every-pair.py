def max_width_ramp(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for p in range(n):
        widest = 0  # the widest ramp that starts at p
        for q in range(p + 1, n):
            if nums[p] <= nums[q]:
                widest = q - p
        best = max(best, widest)
    return best
