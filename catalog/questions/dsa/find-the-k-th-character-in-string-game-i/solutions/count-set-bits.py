def kth_character(k: int) -> str:
    rest = k - 1  # the place, counted from 0
    shifts = 0
    while rest > 0:
        digit = rest & 1  # the last binary digit
        shifts += digit
        rest >>= 1  # drop that digit
    return chr(ord("a") + shifts % 26)
