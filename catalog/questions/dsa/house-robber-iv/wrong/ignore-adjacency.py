def min_capability(nums, k):
    # Wrong on purpose: counts every house under the limit, ignoring that neighbours can't both be robbed.
    def can_rob(limit):
        return sum(1 for x in nums if x <= limit) >= k

    low, high = min(nums), max(nums)
    while low < high:
        mid = (low + high) // 2
        if can_rob(mid):
            high = mid
        else:
            low = mid + 1
    return low
