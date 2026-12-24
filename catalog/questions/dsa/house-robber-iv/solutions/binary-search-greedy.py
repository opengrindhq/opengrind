def min_capability(nums: list[int], k: int) -> int:
    low, high = min(nums), max(nums)
    while low < high:
        mid = (low + high) // 2
        # Rob the leftmost house within the limit, then skip its neighbour.
        count = 0
        i = 0
        while i < len(nums):
            amount = nums[i]
            if amount <= mid:
                count += 1
                i += 2
            else:
                i += 1
        if count >= k:
            high = mid  # every bigger limit works too; mid may still be the smallest
        else:
            low = mid + 1  # mid is too small, so every smaller limit is too
    return low
