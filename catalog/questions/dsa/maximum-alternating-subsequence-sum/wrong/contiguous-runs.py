def max_alternating_sum(nums: list[int]) -> int:
    # Wrong on purpose: only runs of neighbouring numbers are tried, so no number is ever skipped.
    best = 0
    for start in range(len(nums)):
        total = 0
        for j in range(start, len(nums)):
            total += nums[j] if (j - start) % 2 == 0 else -nums[j]
            best = max(best, total)
    return best
