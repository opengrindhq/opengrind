def smallest_number_with_digit_product(n: int) -> int:
    if n == 1:
        return 1
    digits = []
    for d in range(9, 1, -1):
        while n % d == 0:
            digits.append(d)
            n //= d
    if n != 1:
        return 0
    value = 0
    for digit in sorted(digits):
        value = value * 10 + digit
        if value > 2**31 - 1:
            return 0
    return value
