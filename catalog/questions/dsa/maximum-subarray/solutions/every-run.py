def max_sub_array(nums: list[int]) -> int:
    n = len(nums)
    best = nums[0]
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += nums[end]  # the run from start to end
            best = max(best, total)
    return best
