def get_concatenation(nums: list[int]) -> list[int]:
    # Wrong on purpose: the second block is written backwards.
    return nums + nums[::-1]
