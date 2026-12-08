def is_array_special(nums: list[int]) -> bool:
    # Wrong on purpose: assumes the array must start with an even number.
    return all(value % 2 == i % 2 for i, value in enumerate(nums))
