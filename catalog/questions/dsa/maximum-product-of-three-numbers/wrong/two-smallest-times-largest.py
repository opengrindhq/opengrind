def maximum_product(nums: list[int]) -> int:
    # Wrong on purpose: only the two smallest times the largest is tried, so all-positive inputs fail.
    values = sorted(nums)
    return values[0] * values[1] * values[-1]
