def binary_fraction(n: float) -> str:
    # Wrong on purpose: allows 32 digits after the point, one more than the answer limit allows.
    if n == 0:
        return "0"
    bits = []
    while n > 0 and len(bits) < 32:
        n *= 2
        if n >= 1:
            bits.append("1")
            n -= 1
        else:
            bits.append("0")
    if n > 0:
        return "ERROR"
    return "0." + "".join(bits)
