def minimum_deletions(nums: list[int]) -> int:
    n = len(nums)
    low = nums.index(min(nums))
    high = nums.index(max(nums))
    first, second = min(low, high), max(low, high)
    from_front = second + 1
    from_back = n - first
    one_each_end = (first + 1) + (n - second)
    return min(from_front, from_back, one_each_end)
