def split_num(num: int) -> int:
    # Wrong on purpose: sorts the digits, then cuts the list in half, so one number gets all the small digits.
    digits = sorted(str(num))
    half = (len(digits) + 1) // 2
    return int("".join(digits[:half])) + int("".join(digits[half:]))
