def maximum_product(nums: list[int]) -> int:
    # Wrong on purpose: takes the three values with the biggest size and ignores their signs.
    ordered = sorted(nums, key=abs)
    return ordered[-1] * ordered[-2] * ordered[-3]
