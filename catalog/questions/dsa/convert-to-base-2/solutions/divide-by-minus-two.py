def base_neg2(n: int) -> str:
    if n == 0:
        return "0"
    digits = []
    while n != 0:
        bit = n & 1
        digits.append(str(bit))
        n = (n - bit) // -2
    return "".join(reversed(digits))
