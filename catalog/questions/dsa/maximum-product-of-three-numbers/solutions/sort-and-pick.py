def maximum_product(nums: list[int]) -> int:
    values = sorted(nums)
    right = values[-1] * values[-2] * values[-3]  # the three largest
    both = values[0] * values[1] * values[-1]     # the two smallest, possibly both negative, with the largest
    return max(right, both)
