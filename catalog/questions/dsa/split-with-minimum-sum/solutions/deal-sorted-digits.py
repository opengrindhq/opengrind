def split_num(num: int) -> int:
    digits = sorted(str(num))
    first = ""
    second = ""
    # Deal the sorted digits out in turn.
    for i, digit in enumerate(digits):
        if i % 2 == 0:
            first += digit
        else:
            second += digit
    return int(first) + int(second)
