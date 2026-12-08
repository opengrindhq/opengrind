def has_same_digits(s: str) -> bool:
    # Wrong on purpose: stops at three digits, one round too early.
    digits = [int(c) for c in s]
    while len(digits) > 3:
        digits = [(digits[i] + digits[i + 1]) % 10 for i in range(len(digits) - 1)]
    return digits[0] == digits[1]
