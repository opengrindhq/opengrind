def min_capability(nums, k):
    def can_rob(limit):
        # Take the leftmost house under the limit, then skip its neighbour.
        count = 0
        i = 0
        while i < len(nums):
            if nums[i] <= limit:
                count += 1
                i += 2
            else:
                i += 1
        return count >= k

    low, high = min(nums), max(nums)
    while low < high:
        mid = (low + high) // 2
        if can_rob(mid):
            high = mid
        else:
            low = mid + 1
    return low
