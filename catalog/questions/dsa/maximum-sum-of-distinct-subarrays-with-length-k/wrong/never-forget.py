def maximum_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: values that leave the window are never taken out of the counts.
    counts = {}
    total = 0
    best = 0
    for i, value in enumerate(nums):
        counts[value] = counts.get(value, 0) + 1
        total += value
        if i >= k:
            total -= nums[i - k]
        window = nums[max(0, i - k + 1):i + 1]  # what is really inside; the check below never looks at it
        if len(counts) == k:
            best = max(best, total)
    return best
