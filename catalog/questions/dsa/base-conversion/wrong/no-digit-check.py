def to_decimal(digits: str, base: int) -> int:
    # Wrong on purpose: the characters are never checked against the base.
    total = 0
    for ch in digits:
        shifted = total * base
        total = shifted + int(ch, 16)
    return total
