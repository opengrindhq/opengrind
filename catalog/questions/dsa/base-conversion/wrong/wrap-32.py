def to_decimal(digits: str, base: int) -> int:
    # Wrong on purpose: the total is kept in 32 bits, so a large value wraps around.
    total = 0
    for ch in digits:
        value = int(ch, 16)
        if value >= base:
            return -1
        shifted = total * base
        total = (shifted + value) & 0xFFFFFFFF
    return total if total <= 1_000_000_000 else -1
