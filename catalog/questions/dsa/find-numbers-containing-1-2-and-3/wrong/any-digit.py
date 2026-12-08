def find_numbers(nums: list[int]) -> list[int]:
    # Wrong on purpose: keeps a number that has any one of the digits, not all three.
    return sorted({n for n in nums if '1' in str(n) or '2' in str(n) or '3' in str(n)})
