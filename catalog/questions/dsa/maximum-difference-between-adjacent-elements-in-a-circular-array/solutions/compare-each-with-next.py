def max_adjacent_distance(nums: list[int]) -> int:
    n = len(nums)
    best = 0
    for i in range(n):
        j = (i + 1) % n  # the last position wraps around to the first
        gap = abs(nums[i] - nums[j])
        best = max(best, gap)
    return best
