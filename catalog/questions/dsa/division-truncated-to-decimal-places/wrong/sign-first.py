def divide_truncated(x: int, y: int, n: int) -> str:
    # Wrong on purpose: prints the minus sign even when every digit that is kept is zero.
    sign = '-' if x != 0 and (x < 0) != (y < 0) else ''
    a, b = abs(x), abs(y)
    whole, rem = divmod(a, b)
    digits = []
    for _ in range(n):
        rem *= 10
        digits.append(str(rem // b))
        rem %= b
    return sign + str(whole) + '.' + ''.join(digits)
