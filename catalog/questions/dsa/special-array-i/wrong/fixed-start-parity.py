def is_array_special(nums: list[int]) -> bool:
    # Wrong on purpose: expects an even number at every even index and an odd one at every odd index.
    return all(value % 2 == i % 2 for i, value in enumerate(nums))
