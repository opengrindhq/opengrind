def maximum_product(nums: list[int]) -> int:
    values = sorted(nums)
    # The best triple is the three largest, or the two smallest (possibly both negative) with the largest.
    return max(values[-1] * values[-2] * values[-3], values[0] * values[1] * values[-1])
