def max_width_ramp(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for p in range(n):
        for q in range(p + 1, n):
            if nums[p] <= nums[q]:
                best = max(best, q - p)
    return best
