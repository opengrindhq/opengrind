def missing_digit(equation: str) -> int:
    # Wrong on purpose: // throws the remainder away, so a B that is too small can still seem to give C.
    a, b_text, c = equation.replace("=", " ").replace("/", " ").split()
    for digit in range(10):
        b_filled = b_text.replace("x", str(digit))
        if b_filled[0] == "0":
            continue
        if int(a) // int(b_filled) == int(c):
            return digit
    return -1
