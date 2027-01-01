def binary_fraction(n: float) -> str:
    if n == 0:
        return "0"
    bits = []
    place = 0.5  # what the first digit after the point is worth
    while n > 0 and len(bits) < 30:
        if n >= place:
            digit = "1"
            n -= place
        else:
            digit = "0"
        bits.append(digit)
        place /= 2
    if n > 0:
        return "ERROR"
    return "0." + "".join(bits)
