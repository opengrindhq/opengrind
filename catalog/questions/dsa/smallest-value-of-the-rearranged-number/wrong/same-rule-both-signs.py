def smallest_number(num: int) -> int:
    # Wrong on purpose: the positive rule is applied to negative numbers too.
    if num == 0:
        return 0
    sign = -1 if num < 0 else 1
    digits = sorted(str(abs(num)))
    first = next(i for i, d in enumerate(digits) if d != "0")
    lead = digits.pop(first)
    return sign * int(lead + "".join(digits))
