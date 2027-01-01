def minimum_right_shifts(nums: list[int]) -> int:
    n = len(nums)
    for shifts in range(n):
        # After this many right shifts, the value from position start is at the front.
        start = (n - shifts) % n
        row = nums[start:] + nums[:start]
        in_order = True
        for i in range(n - 1):
            value = row[i]
            after = row[i + 1]
            if value > after:
                in_order = False
                break
        if in_order:
            return shifts
    return -1
