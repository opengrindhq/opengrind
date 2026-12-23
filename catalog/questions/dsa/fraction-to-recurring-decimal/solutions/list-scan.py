def fraction_to_decimal(numerator: int, denominator: int) -> str:
    if numerator == 0:
        return "0"
    sign = "-" if (numerator < 0) != (denominator < 0) else ""
    num, den = abs(numerator), abs(denominator)
    whole, first = divmod(num, den)
    if first == 0:
        return sign + str(whole)
    digits = []
    seen = []
    leftover = first
    while leftover and leftover not in seen:
        seen.append(leftover)
        amount = leftover * 10
        digit, leftover = divmod(amount, den)
        digits.append(str(digit))
    if leftover:
        start = seen.index(leftover)
        decimal = "".join(digits[:start]) + "(" + "".join(digits[start:]) + ")"
    else:
        decimal = "".join(digits)
    return f"{sign}{whole}.{decimal}"
