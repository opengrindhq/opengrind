def fraction_to_decimal(numerator: int, denominator: int) -> str:
    if numerator == 0:
        return "0"
    sign = "-" if (numerator < 0) != (denominator < 0) else ""
    num, den = abs(numerator), abs(denominator)
    whole, leftover = divmod(num, den)
    if leftover == 0:
        return sign + str(whole)
    digits = []
    position = {}
    while leftover and leftover not in position:
        position[leftover] = len(digits)
        amount = leftover * 10
        digit, leftover = divmod(amount, den)
        digits.append(str(digit))
    if leftover:
        start = position[leftover]
        decimal = "".join(digits[:start]) + "(" + "".join(digits[start:]) + ")"
    else:
        decimal = "".join(digits)
    return f"{sign}{whole}.{decimal}"
