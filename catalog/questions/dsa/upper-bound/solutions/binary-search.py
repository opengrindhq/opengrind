def upper_bound(nums: list[int], x: int) -> int:
    low, high = 0, len(nums)
    while low < high:
        mid = (low + high) // 2
        value = nums[mid]
        if value > x:
            high = mid  # mid may be the answer, nothing after it can be
        else:
            low = mid + 1  # neither mid nor anything before it is greater
    return low
