def find_max_consecutive_ones(nums: list[int]) -> int:
    # Wrong on purpose: counts every 1 in the list, whether or not they touch.
    return sum(nums)
