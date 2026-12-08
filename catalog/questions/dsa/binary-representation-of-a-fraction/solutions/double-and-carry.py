def binary_fraction(n: float) -> str:
    if n == 0:
        return "0"
    bits = []
    while n > 0 and len(bits) < 30:
        n *= 2
        if n >= 1:
            bits.append("1")
            n -= 1
        else:
            bits.append("0")
    if n > 0:
        return "ERROR"
    return "0." + "".join(bits)
