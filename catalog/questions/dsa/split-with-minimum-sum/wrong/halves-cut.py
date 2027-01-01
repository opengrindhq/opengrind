def split_num(num: int) -> int:
    # Wrong on purpose: sorts the digits, then cuts the list in half, so one number gets all the small digits.
    digits = sorted(str(num))
    half = (len(digits) + 1) // 2
    first = ""
    second = ""
    for i, digit in enumerate(digits):
        if i < half:
            first += digit
        else:
            second += digit
    return int(first) + int(second)
