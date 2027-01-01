def common_digit(a: int, b: int, c: int) -> int:
    digits_b, digits_c = str(b), str(c)
    for digit in str(a):  # the answer must be a digit of a
        place_b = digits_b.find(digit)  # -1 when it isn't there
        place_c = digits_c.find(digit)
        if place_b >= 0 and place_c >= 0:
            return int(digit)
    return -1
