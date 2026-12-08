def find_matrix(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: one row with each value once, so repeats are dropped.
    return [list(dict.fromkeys(nums))]
