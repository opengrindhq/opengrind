def maximum_product(nums: list[int]) -> int:
    # Wrong on purpose: only the three largest values are ever multiplied.
    values = sorted(nums)
    return values[-1] * values[-2] * values[-3]
