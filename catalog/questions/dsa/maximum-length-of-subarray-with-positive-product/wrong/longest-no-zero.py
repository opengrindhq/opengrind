def get_max_len(nums: list[int]) -> int:
    # Wrong on purpose: counts the longest stretch with no zero and ignores the signs.
    best = run = 0
    for x in nums:
        run = 0 if x == 0 else run + 1
        best = max(best, run)
    return best
