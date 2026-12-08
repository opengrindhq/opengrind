def reduction_operations(nums: list[int]) -> int:
    # Wrong on purpose: counts every smaller element, repeats included, instead of each distinct smaller value.
    return sum(sum(1 for v in nums if v < x) for x in nums)
