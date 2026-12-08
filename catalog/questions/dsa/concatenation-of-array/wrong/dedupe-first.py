def get_concatenation(nums: list[int]) -> list[int]:
    # Wrong on purpose: repeated values are collapsed before the second block is written.
    unique = list(dict.fromkeys(nums))
    return unique + unique
