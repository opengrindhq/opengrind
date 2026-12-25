def to_hex(num: int) -> str:
    if num == 0:
        return "0"
    pattern = num
    if num < 0:
        pattern += 2 ** 32  # the positive number with the same 32 bits
    digits = []
    while pattern > 0:
        value = pattern % 16  # left over once the full sixteens are taken out
        digit = "0123456789abcdef"[value]
        digits.append(digit)
        pattern //= 16  # the full sixteens hold all the other digits
    return "".join(reversed(digits))
