def smallest_number_with_digit_product(n: int) -> int:
    # Wrong on purpose: take the smallest digit factors first instead of the largest.
    if n == 1:
        return 1
    digits = []
    for d in range(2, 10):
        while n % d == 0:
            digits.append(d)
            n //= d
    if n != 1:
        return 0
    value = 0
    for d in sorted(digits):
        value = value * 10 + d
    return value
