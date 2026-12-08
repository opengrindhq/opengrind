def to_decimal(digits: str, base: int) -> int:
    # Wrong on purpose: the digits are never checked against the base.
    value = 0
    for ch in digits:
        value = value * base + int(ch, 16)
    return value
