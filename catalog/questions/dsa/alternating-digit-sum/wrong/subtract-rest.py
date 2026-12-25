def alternate_digit_sum(n: int) -> int:
    # Wrong on purpose: the first digit is added and every digit after it is taken away.
    digits = [int(d) for d in str(n)]
    return digits[0] - sum(digits[1:])
