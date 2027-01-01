def binary_fraction(n: float) -> str:
    if n == 0:
        return "0"
    bits = []
    while n > 0 and len(bits) < 30:
        doubled = n * 2
        if doubled >= 1:
            digit = "1"
            n = doubled - 1
        else:
            digit = "0"
            n = doubled
        bits.append(digit)
    if n > 0:
        return "ERROR"
    return "0." + "".join(bits)
