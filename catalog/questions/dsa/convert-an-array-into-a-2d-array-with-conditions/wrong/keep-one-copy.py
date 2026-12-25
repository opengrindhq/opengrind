def find_matrix(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: one copy of each value in a single row, so the repeats are dropped.
    return [list(dict.fromkeys(nums))]
