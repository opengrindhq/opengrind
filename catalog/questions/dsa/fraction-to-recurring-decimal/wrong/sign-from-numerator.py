def fraction_to_decimal(numerator: int, denominator: int) -> str:
    # Wrong on purpose: the sign is read from the numerator only.
    if numerator == 0:
        return "0"
    sign = "-" if numerator < 0 else ""
    num, den = abs(numerator), abs(denominator)
    whole, leftover = divmod(num, den)
    if leftover == 0:
        return sign + str(whole)
    digits = []
    position = {}
    while leftover and leftover not in position:
        position[leftover] = len(digits)
        digit, leftover = divmod(leftover * 10, den)
        digits.append(str(digit))
    if leftover:
        start = position[leftover]
        decimal = "".join(digits[:start]) + "(" + "".join(digits[start:]) + ")"
    else:
        decimal = "".join(digits)
    return f"{sign}{whole}.{decimal}"
