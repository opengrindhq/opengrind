def to_hex(num: int) -> str:
    # Wrong on purpose: writes the size of the number and a minus sign.
    if num == 0:
        return "0"
    sign = "-" if num < 0 else ""
    n = abs(num)
    digits = []
    while n > 0:
        digits.append("0123456789abcdef"[n % 16])
        n //= 16
    return sign + "".join(reversed(digits))
