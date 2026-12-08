def find_lonely(nums: list[int]) -> list[int]:
    # Wrong on purpose: a set forgets how many times a value appears, so a repeated value can still look lonely.
    present = set(nums)
    return [x for x in present if x - 1 not in present and x + 1 not in present]
