def minimum_right_shifts(nums: list[int]) -> int:
    n = len(nums)
    drops = 0
    at = n - 1
    for i in range(n):
        # After the last value comes the first one: the row is read as a ring.
        j = (i + 1) % n
        value = nums[i]
        after = nums[j]
        if value > after:
            drops += 1
            at = i
    if drops > 1:
        return -1
    # The values after the drop must all come round to the front, one for each shift.
    return n - 1 - at
