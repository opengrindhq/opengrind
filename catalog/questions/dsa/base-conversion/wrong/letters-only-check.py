def to_decimal(digits: str, base: int) -> int:
    # Wrong on purpose: only the letters are checked against the base.
    total = 0
    for ch in digits:
        value = int(ch, 16)
        if ch.isalpha() and value >= base:
            return -1
        shifted = total * base
        total = shifted + value
    return total
