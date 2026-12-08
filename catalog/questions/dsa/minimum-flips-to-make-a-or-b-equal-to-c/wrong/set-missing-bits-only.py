def min_flips(a: int, b: int, c: int) -> int:
    # Wrong on purpose: only counts the bits that c needs and neither number has.
    return bin(c & ~(a | b)).count("1")
