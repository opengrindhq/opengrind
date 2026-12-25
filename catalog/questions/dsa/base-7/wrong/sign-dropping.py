def convert_to_base7(num: int) -> str:
    # Wrong on purpose: converts the size of the number and never adds the minus sign.
    n = abs(num)
    if n == 0:
        return "0"
    digits = []
    while n > 0:
        digit = n % 7
        digits.append(str(digit))
        n //= 7
    return "".join(reversed(digits))
