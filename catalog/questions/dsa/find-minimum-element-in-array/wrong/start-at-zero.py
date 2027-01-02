def find_minimum(nums: list[int]) -> int:
    # Wrong on purpose: zero may not be in the array, and it beats every positive value.
    low = 0
    for value in nums:
        if value < low:
            low = value
    return low
