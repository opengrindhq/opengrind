def max_sum(nums, m, k):
    best = 0
    for start in range(len(nums) - k + 1):
        # Rebuild the window from scratch: its different values and its sum.
        seen = set()
        total = 0
        for value in nums[start:start + k]:
            seen.add(value)
            total += value
        if len(seen) >= m:
            best = max(best, total)
    return best
