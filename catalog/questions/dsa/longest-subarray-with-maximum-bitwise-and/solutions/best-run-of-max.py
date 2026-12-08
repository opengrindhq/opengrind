def longest_subarray(nums: list[int]) -> int:
    top = max(nums)
    best = run = 0
    for x in nums:
        run = run + 1 if x == top else 0
        best = max(best, run)
    return best
