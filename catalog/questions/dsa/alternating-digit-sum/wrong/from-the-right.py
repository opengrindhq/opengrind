def alternate_digit_sum(n: int) -> int:
    # Wrong on purpose: the signs are counted from the last digit instead of the first.
    total = 0
    sign = 1
    for digit in reversed(str(n)):
        total += sign * int(digit)
        sign = -sign
    return total
