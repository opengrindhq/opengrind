def max_sum(nums, m, k):
    best = 0
    for start in range(len(nums) - k + 1):
        # Rebuild the window from scratch: its distinct values and its sum.
        seen = set()
        total = 0
        for x in nums[start:start + k]:
            seen.add(x)
            total += x
        if len(seen) >= m:
            best = max(best, total)
    return best
