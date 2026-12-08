def min_operations(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    i = 0
    while i < n:
        if nums[i] == 0:
            if i + 2 >= n:
                return -1
            count += 1
            i += 3
        else:
            i += 1
    return count
