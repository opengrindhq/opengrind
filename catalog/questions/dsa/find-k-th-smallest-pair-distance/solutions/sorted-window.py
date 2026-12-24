def smallest_distance_pair(nums: list[int], k: int) -> int:
    a = sorted(nums)
    lo, hi = 0, a[-1] - a[0]
    while lo < hi:
        mid = (lo + hi) // 2
        # Each right end pairs with every position from left up to it: all are within mid.
        pairs = 0
        left = 0
        for right in range(len(a)):
            while a[right] - a[left] > mid:
                left += 1
            partners = right - left
            pairs += partners
        if pairs >= k:
            hi = mid
        else:
            lo = mid + 1
    return lo
