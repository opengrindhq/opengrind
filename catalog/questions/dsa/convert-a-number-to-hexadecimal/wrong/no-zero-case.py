def to_hex(num: int) -> str:
    # Wrong on purpose: correct for every value except zero, which gives an empty string.
    pattern = num
    if num < 0:
        pattern += 2 ** 32
    digits = []
    while pattern > 0:
        value = pattern % 16
        digit = "0123456789abcdef"[value]
        digits.append(digit)
        pattern //= 16
    return "".join(reversed(digits))
