def smaller_numbers_than_current(nums: list[int]) -> list[int]:
    # Wrong on purpose: counts the different smaller values instead of every smaller number.
    return [len({y for y in nums if y < x}) for x in nums]
