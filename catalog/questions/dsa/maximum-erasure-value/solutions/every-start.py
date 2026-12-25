def maximum_unique_subarray(nums):
    best = 0
    n = len(nums)
    for start in range(n):
        seen = set()
        total = 0
        for end in range(start, n):
            if nums[end] in seen:
                break  # every longer run from this start holds both copies too
            seen.add(nums[end])
            total += nums[end]
            best = max(best, total)
    return best
