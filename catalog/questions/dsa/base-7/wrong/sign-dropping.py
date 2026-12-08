def convert_to_base7(num: int) -> str:
    # Wrong on purpose: converts the absolute value and never adds the minus sign.
    n = abs(num)
    if n == 0:
        return "0"
    digits = []
    while n > 0:
        digits.append(str(n % 7))
        n //= 7
    return "".join(reversed(digits))
