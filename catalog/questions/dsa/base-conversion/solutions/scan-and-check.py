def to_decimal(digits: str, base: int) -> int:
    value = 0
    for ch in digits:
        # Read a character as hex: 0 to 9 stay 0 to 9, and A to F become 10 to 15.
        d = int(ch, 16)
        if d >= base:
            return -1
        value = value * base + d
    return value
