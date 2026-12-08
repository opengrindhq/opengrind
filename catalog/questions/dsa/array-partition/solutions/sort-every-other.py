def array_pair_sum(nums: list[int]) -> int:
    ordered = sorted(nums)
    return sum(ordered[::2])
