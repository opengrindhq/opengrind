def to_hex(num: int) -> str:
    if num == 0:
        return "0"
    if num < 0:
        num += 2 ** 32
    digits = []
    while num > 0:
        digits.append("0123456789abcdef"[num % 16])
        num //= 16
    return "".join(reversed(digits))
