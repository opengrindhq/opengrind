def construct_transformed_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: a negative value is treated as a move to the right.
    n = len(nums)
    return [0 if v == 0 else nums[(i + abs(v)) % n] for i, v in enumerate(nums)]
