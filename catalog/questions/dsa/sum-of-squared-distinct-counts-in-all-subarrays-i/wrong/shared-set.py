def sum_counts(nums: list[int]) -> int:
    # Wrong on purpose: one set is kept across all starts, so values from earlier subarrays still count.
    total = 0
    seen = set()
    for start in range(len(nums)):
        for end in range(start, len(nums)):
            seen.add(nums[end])
            total += len(seen) ** 2
    return total
