def alternate_digit_sum(n: int) -> int:
    total = 0
    sign = 1
    for digit in str(n):
        term = sign * int(digit)
        total += term
        sign = -sign
    return total
