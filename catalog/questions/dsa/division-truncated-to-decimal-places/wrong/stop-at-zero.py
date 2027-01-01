def divide_truncated(x: int, y: int, n: int) -> str:
    # Wrong on purpose: stops as soon as nothing is left over, so the zeros at the end are missing.
    a, b = abs(x), abs(y)
    whole, rem = divmod(a, b)
    digits = []
    while rem > 0 and len(digits) < n:
        rem *= 10
        digits.append(str(rem // b))
        rem %= b
    is_zero = whole == 0 and all(d == '0' for d in digits)
    sign = '-' if (x < 0) != (y < 0) and not is_zero else ''
    return sign + str(whole) + '.' + ''.join(digits)
