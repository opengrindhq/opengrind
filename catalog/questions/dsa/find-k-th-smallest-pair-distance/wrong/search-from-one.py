def smallest_distance_pair(nums: list[int], k: int) -> int:
    # Wrong on purpose: the search starts at 1, so a gap of 0 is never returned.
    nums = sorted(nums)
    lo, hi = 1, nums[-1] - nums[0]
    while lo < hi:
        mid = (lo + hi) // 2
        pairs = 0
        left = 0
        for right in range(len(nums)):
            while nums[right] - nums[left] > mid:
                left += 1
            pairs += right - left
        if pairs >= k:
            hi = mid
        else:
            lo = mid + 1
    return lo
