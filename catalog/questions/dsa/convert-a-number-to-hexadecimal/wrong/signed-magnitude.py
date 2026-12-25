def to_hex(num: int) -> str:
    # Wrong on purpose: writes the size of the number and a minus sign.
    if num == 0:
        return "0"
    sign = "-" if num < 0 else ""
    size = abs(num)
    digits = []
    while size > 0:
        value = size % 16
        digit = "0123456789abcdef"[value]
        digits.append(digit)
        size //= 16
    return sign + "".join(reversed(digits))
