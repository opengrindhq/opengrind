def max_product(nums: list[int]) -> int:
    ordered = sorted(nums)
    return (ordered[-1] - 1) * (ordered[-2] - 1)
