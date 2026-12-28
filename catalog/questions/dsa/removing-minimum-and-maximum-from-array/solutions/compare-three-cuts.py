def minimum_deletions(nums: list[int]) -> int:
    n = len(nums)
    # Positions of the smallest and the largest value so far.
    low = 0
    high = 0
    for i in range(1, n):
        if nums[i] < nums[low]:
            low = i
        if nums[i] > nums[high]:
            high = i
    first, second = min(low, high), max(low, high)
    from_front = second + 1
    from_back = n - first
    one_each_end = (first + 1) + (n - second)
    fewest = min(from_front, from_back, one_each_end)
    return fewest
