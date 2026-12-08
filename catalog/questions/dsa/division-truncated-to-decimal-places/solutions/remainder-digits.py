def divide_truncated(x: int, y: int, n: int) -> str:
    a, b = abs(x), abs(y)
    whole, rem = divmod(a, b)
    digits = []
    for _ in range(n):
        rem *= 10
        digits.append(str(rem // b))
        rem %= b
    is_zero = whole == 0 and all(d == '0' for d in digits)
    sign = '-' if (x < 0) != (y < 0) and not is_zero else ''
    return sign + str(whole) + '.' + ''.join(digits)
