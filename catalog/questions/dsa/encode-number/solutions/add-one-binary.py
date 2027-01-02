def encode_number(num: int) -> str:
    rest = num + 1
    digits = []
    while rest > 1:  # the last 1 left is the leading digit, which the code leaves out
        digit = rest % 2
        digits.append(str(digit))
        rest //= 2
    return "".join(reversed(digits))  # the last digit was found first
