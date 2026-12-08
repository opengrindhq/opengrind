def to_decimal(digits: str, base: int) -> int:
    # Wrong on purpose: a digit equal to the base is accepted.
    value = 0
    for ch in digits:
        d = int(ch, 16)
        if d > base:
            return -1
        value = value * base + d
    return value
