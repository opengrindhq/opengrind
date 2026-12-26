def to_decimal(digits: str, base: int) -> int:
    total = 0
    for ch in digits:
        # The value of the character: 0 to 9 stay 0 to 9, and A to F become 10 to 15.
        value = int(ch, 16)
        # A character may be used only when its value is below the base.
        if value >= base:
            return -1
        # The characters read so far move one place left, so together they are worth base times as much.
        shifted = total * base
        total = shifted + value
    return total
