def minimum_right_shifts(nums: list[int]) -> int:
    n = len(nums)
    # Positions where a value is bigger than the one after it, wrapping from the last value to the first.
    breaks = [i for i in range(n) if nums[i] > nums[(i + 1) % n]]
    if not breaks:
        return 0
    if len(breaks) > 1:
        return -1
    # The smallest value sits right after the single break and must travel to index 0.
    return n - 1 - breaks[0]
