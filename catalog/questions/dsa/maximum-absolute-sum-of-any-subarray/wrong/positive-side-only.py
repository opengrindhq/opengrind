def max_absolute_sum(nums: list[int]) -> int:
    # Wrong on purpose: tracks only the best run sum, never the most negative one.
    best = 0
    current = 0
    for x in nums:
        current = max(x, current + x)
        best = max(best, current)
    return best
