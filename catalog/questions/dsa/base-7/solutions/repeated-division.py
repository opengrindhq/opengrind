def convert_to_base7(num: int) -> str:
    if num == 0:
        return "0"
    sign = "-" if num < 0 else ""
    n = abs(num)
    digits = []
    while n > 0:
        digit = n % 7  # left over once the full packs of 7 are made
        digits.append(str(digit))
        n //= 7  # the full packs, to be packed in their turn
    return sign + "".join(reversed(digits))
