def smallest_number(num: int) -> int:
    if num == 0:
        return 0
    digits = sorted(str(abs(num)))
    if num < 0:
        # The bigger the size of a negative number, the smaller its value.
        return -int("".join(reversed(digits)))
    first = next(i for i, d in enumerate(digits) if d != "0")
    lead = digits.pop(first)
    return int(lead + "".join(digits))
