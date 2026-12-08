def max_smallest_pair_sum(nums: list[int]) -> int:
    # Wrong on purpose: add the two largest values in the whole array.
    top = sorted(nums)[-2:]
    return sum(top)
