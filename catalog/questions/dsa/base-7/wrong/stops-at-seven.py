def convert_to_base7(num: int) -> str:
    # Wrong on purpose: loops only while the number is above 7, then writes what is left as one digit.
    if num == 0:
        return "0"
    sign = "-" if num < 0 else ""
    n = abs(num)
    digits = []
    while n > 7:
        digits.append(str(n % 7))
        n //= 7
    digits.append(str(n))
    return sign + "".join(reversed(digits))
