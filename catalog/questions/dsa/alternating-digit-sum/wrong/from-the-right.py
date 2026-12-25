def alternate_digit_sum(n: int) -> int:
    # Wrong on purpose: the signs start on the right instead of the left.
    total = 0
    sign = 1
    for digit in reversed(str(n)):
        term = sign * int(digit)
        total += term
        sign = -sign
    return total
