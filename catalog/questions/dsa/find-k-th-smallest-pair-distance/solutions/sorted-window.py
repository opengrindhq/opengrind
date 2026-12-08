def smallest_distance_pair(nums: list[int], k: int) -> int:
    nums = sorted(nums)
    lo, hi = 0, nums[-1] - nums[0]
    while lo < hi:
        mid = (lo + hi) // 2
        # Each right end pairs with every left end whose value is within mid of it.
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
