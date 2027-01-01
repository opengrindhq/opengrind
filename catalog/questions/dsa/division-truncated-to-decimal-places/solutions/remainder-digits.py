def divide_truncated(x: int, y: int, n: int) -> str:
    a, b = abs(x), abs(y)
    whole, first = divmod(a, b)
    rem = first
    digits = []
    for _ in range(n):
        tens = rem * 10
        digit = tens // b
        used = digit * b
        rem = tens - used
        digits.append(str(digit))
    is_zero = whole == 0 and all(d == '0' for d in digits)
    sign = '-' if (x < 0) != (y < 0) and not is_zero else ''
    return sign + str(whole) + '.' + ''.join(digits)
