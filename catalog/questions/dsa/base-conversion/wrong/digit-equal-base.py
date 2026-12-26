def to_decimal(digits: str, base: int) -> int:
    # Wrong on purpose: a character whose value equals the base is accepted.
    total = 0
    for ch in digits:
        value = int(ch, 16)
        if value > base:
            return -1
        shifted = total * base
        total = shifted + value
    return total
