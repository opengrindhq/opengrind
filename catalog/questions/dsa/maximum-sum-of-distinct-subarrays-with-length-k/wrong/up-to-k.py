def maximum_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts distinct runs of any length up to k, not only runs of exactly k.
    best = 0
    for start in range(len(nums)):
        seen = set()
        total = 0
        for end in range(start, min(start + k, len(nums))):
            if nums[end] in seen:
                break
            seen.add(nums[end])
            total += nums[end]
            best = max(best, total)
    return best
