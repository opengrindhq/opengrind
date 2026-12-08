def to_decimal(digits: str, base: int) -> int:
    # Wrong on purpose: the total is kept in 32 bits, so a large value wraps around.
    value = 0
    for ch in digits:
        d = int(ch, 16)
        if d >= base:
            return -1
        value = (value * base + d) & 0xFFFFFFFF
    return value if value <= 1_000_000_000 else -1
