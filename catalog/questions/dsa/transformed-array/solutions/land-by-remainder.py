def construct_transformed_array(nums: list[int]) -> list[int]:
    n = len(nums)
    # A zero value lands on its own position, which holds 0, so no special case is needed.
    return [nums[(i + v) % n] for i, v in enumerate(nums)]
