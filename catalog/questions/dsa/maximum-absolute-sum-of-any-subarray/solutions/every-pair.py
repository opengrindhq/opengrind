def max_absolute_sum(nums: list[int]) -> int:
    best = 0
    n = len(nums)
    for left in range(n):
        total = 0
        for right in range(left, n):
            total += nums[right]
            best = max(best, abs(total))
    return best
