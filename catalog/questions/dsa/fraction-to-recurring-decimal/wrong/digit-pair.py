def fraction_to_decimal(numerator: int, denominator: int) -> str:
    # Wrong on purpose: stops at two equal digits in a row, instead of a repeated amount left over.
    if numerator == 0:
        return "0"
    sign = "-" if (numerator < 0) != (denominator < 0) else ""
    num, den = abs(numerator), abs(denominator)
    whole, leftover = divmod(num, den)
    if leftover == 0:
        return sign + str(whole)
    digits = []
    while leftover and len(digits) < 10000:
        digit, leftover = divmod(leftover * 10, den)
        digits.append(str(digit))
        if len(digits) >= 2 and digits[-1] == digits[-2]:
            break
    if leftover == 0:
        decimal = "".join(digits)
    else:
        start = max(len(digits) - 2, 0)
        decimal = "".join(digits[:start]) + "(" + "".join(digits[start:]) + ")"
    return f"{sign}{whole}.{decimal}"
