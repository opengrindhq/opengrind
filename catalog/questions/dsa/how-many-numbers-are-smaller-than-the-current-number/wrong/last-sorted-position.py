def smaller_numbers_than_current(nums: list[int]) -> list[int]:
    # Wrong on purpose: the table keeps the last position of each value, so equal numbers are counted too.
    position = {v: i for i, v in enumerate(sorted(nums))}
    return [position[x] for x in nums]
