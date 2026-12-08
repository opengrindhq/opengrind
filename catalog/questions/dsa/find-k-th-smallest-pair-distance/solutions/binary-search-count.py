def smallest_distance_pair(nums: list[int], k: int) -> int:
    lo, hi = 0, max(nums) - min(nums)
    while lo < hi:
        mid = (lo + hi) // 2
        pairs = 0
        for i in range(len(nums)):
            for j in range(i + 1, len(nums)):
                if abs(nums[i] - nums[j]) <= mid:
                    pairs += 1
        if pairs >= k:
            hi = mid
        else:
            lo = mid + 1
    return lo
