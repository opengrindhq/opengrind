def encode_number(num: int) -> str:
    rest = num + 1
    digits = ""
    while rest > 1:
        digits += str(rest % 2)
        rest //= 2
    return digits
