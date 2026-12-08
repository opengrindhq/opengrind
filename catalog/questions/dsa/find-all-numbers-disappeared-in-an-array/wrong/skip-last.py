def find_disappeared_numbers(nums: list[int]) -> list[int]:
    # Wrong on purpose: the loop stops one short of n.
    present = set(nums)
    return [v for v in range(1, len(nums)) if v not in present]
