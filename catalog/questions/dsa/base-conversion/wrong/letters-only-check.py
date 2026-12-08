def to_decimal(digits: str, base: int) -> int:
    # Wrong on purpose: only the letters are checked against the base.
    value = 0
    for ch in digits:
        d = int(ch, 16)
        if ch.isalpha() and d >= base:
            return -1
        value = value * base + d
    return value
