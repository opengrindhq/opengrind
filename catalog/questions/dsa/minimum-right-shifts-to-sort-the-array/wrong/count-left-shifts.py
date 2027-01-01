def minimum_right_shifts(nums: list[int]) -> int:
    # Wrong on purpose: counts the values before the start, which is the number of left shifts.
    n = len(nums)
    drops = 0
    at = n - 1
    for i in range(n):
        if nums[i] > nums[(i + 1) % n]:
            drops += 1
            at = i
    if drops > 1:
        return -1
    return (at + 1) % n
