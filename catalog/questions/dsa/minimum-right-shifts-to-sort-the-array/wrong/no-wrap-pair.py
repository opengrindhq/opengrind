def minimum_right_shifts(nums: list[int]) -> int:
    # Wrong on purpose: never compares the last value with the first.
    n = len(nums)
    drops = 0
    at = n - 1
    for i in range(n - 1):
        if nums[i] > nums[i + 1]:
            drops += 1
            at = i
    if drops > 1:
        return -1
    return n - 1 - at
