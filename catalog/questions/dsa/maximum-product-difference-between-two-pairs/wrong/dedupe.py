def max_product_difference(nums: list[int]) -> int:
    # Wrong on purpose: repeated values are removed first, so a repeated extreme is used only once.
    values = sorted(set(nums))
    return values[-1] * values[-2] - values[0] * values[1]
