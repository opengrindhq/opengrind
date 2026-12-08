def upper_bound(nums: list[int], x: int) -> int:
    low, high = 0, len(nums)
    while low < high:
        mid = (low + high) // 2
        if nums[mid] > x:
            high = mid
        else:
            low = mid + 1
    return low
