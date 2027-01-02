def find_numbers(nums: list[int]) -> list[int]:
    # Wrong on purpose: looks for 1, 2 and 3 side by side in that order, so 321 is lost.
    return sorted({n for n in nums if '123' in str(n)})
